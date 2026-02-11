# VR Arena Blockout + Authoring Toolchain (Unity)

Этот репозиторий — результат тестового задания, расширенный до **внутреннего набора инструментов**, который делает рутинную работу по сборке арены:
- **быстрой** (автоплейсмент, SceneView-хэндлы),
- **безопасной** (жёсткие ограничения по границам 10×20 и размеру баз),
- **повторяемой** (конфиги/пресеты),
- **проверяемой** (детерминированная валидация),
- и **производственной** (авторинг-сцена → bake → чистый runtime-префаб без тулзов).

> Важно: авторинг/валидация/инструменты предназначены **только для внутренней разработки** и **не должны попадать в билд и основную логику игры**.  
> Рантайм-часть ограничена **данными и блокаут-геометрией**, которые формируются при bake.

---

## Где что смотреть

- **Авторинг** (всё, что связано с редактированием/валидацией/хэндлами/запеканием):
  - `ArenaProfile` (ScriptableObject asset) — правила/пресеты/допуски.
  - `ArenaSceneBindings` (MonoBehaviour в authoring-сцене) — привязки к маркерам и корню блокаута.
  - Маркер-компоненты: углы, базы, колонны, корень блокаута.
  - SceneView hard-placement tool — “жёсткие” ограничения перемещений.
  - Inspector UX — кнопки `Apply Layout`, `Validate Now`, `Bake Arena Prefab…`

- **Runtime** (то, что попадает в запечённый префаб и используется в runtime-сцене):
  - `ArenaRuntimeData` — минимальный контейнер данных (bounds, базы, колонны).
  - Блокаут-геометрия (и, опционально, запечённые пол/стены).

---

## Зачем вообще всё это было нагорожено

Тестовое формально просит “накидать кубики”, но в реальном production-процессе VR-арены — это:
- **строгий метраж** (10×20, safety inset),
- **вариативность помещений** (колонны есть/нет),
- **много повторяемых операций** (постановка баз, проверка габаритов, соответствие допускам),
- **высокая цена ошибок** (в VR ошибки масштаба/границ/коллизий быстро превращаются в проблемы качества/безопасности).

Поэтому система сделана как **инструментарий для авторинга**, который:
- не даёт “накосячить” в сцене (жёсткий clamp),
- быстро показывает проблемы (валидация и отчёты),
- позволяет получать **чистый** runtime-результат (prefab bake) без следов тулзов.

---

## Концепция “двух миров”: Authoring vs Runtime

### Authoring scene (редакторская)
Содержит всё, что нужно дизайнеру и внутренней разработке:
- маркеры углов, баз, колонн,
- блокаут-геометрию,
- биндинги, инспектор-кнопки, gizmos,
- SceneView-инструмент жёсткого перемещения.

### Runtime scene (для проверки результата и/или для билда)
Содержит **только** запечённый префаб:
- блокаут-геометрия,
- `ArenaRuntimeData`,
- (опционально) запечённые пол и inward-facing стены.

> Bake делается через `PrefabUtility.SaveAsPrefabAsset`, который создаёт prefab asset из GameObject-корня **без модификации исходных объектов** в сцене. :contentReference[oaicite:0]{index=0}  
> Инструменты редактирования используют SceneView Handles (например `Handles.PositionHandle`) для ощущения “мощного инструмента”. :contentReference[oaicite:1]{index=1}

---

## Архитектура данных и ответственности

### ArenaProfile (data asset)
**Что это:** ScriptableObject-ассет, создаётся через Assets/Create. :contentReference[oaicite:2]{index=2}  
**Содержит только данные:**
- размеры и допуски: `ExpectedPlaySize` (10×20), `SafetyInset`, tolerances,
- правила баз: размер 2×3, минимальные отступы, дистанции,
- режимы: `LayoutMode` (NoColumns/WithColumns),
- пресеты колонн и их footprint/дистанции.

**Не содержит:**
- ссылок на сценовые объекты,
- runtime-логики.

---

### ArenaSceneBindings (scene bindings)
**Что это:** MonoBehaviour в authoring-сцене, “точка входа” инструментов.  
**Зачем нужно:** сценовые ссылки *должны жить в сцене*, а не в ассетах.

**Хранит ссылки:**
- `CornerA` / `CornerB` (маркеры углов),
- список баз (маркеры баз с Team/Slot),
- список колонн (если используются “вручную” вместо пресета),
- `ArenaBlockoutRoot` (корень блокаут-геометрии),
- опциональные материалы пола/стен (для bake).

**Экспонирует:**
- вычисление `BoundsRectXZ` от углов + `SafetyInset`,
- кеш валидации,
- операции `Apply Layout` (авто-плейсмент под профиль).

---

### Marker Components (типизированные ссылки вместо Transform)
Эти компоненты существуют как “умные маркеры” для инструментов:
- `ArenaCornerMarker` — угол A/B, якорь границ.
- `ArenaSpawnBaseMarker` — team/slot, опциональный override size, расчёт footprint.
- `ArenaTrackingColumnMarker` — footprint (например квадрат/side length), расчёт footprint.
- `ArenaBlockoutRoot` — пометка “всё, что внутри — блокаут”, чтобы:
  - двигать/проверять блоки единообразно,
  - ограничивать перемещения блокаута границами.

---

## Validation System

Единая точка входа:

- `ArenaValidation.Validate(profile, bindings, editorFull)` → `ValidationReport`

Свойства системы:
- **детерминированная и без побочных эффектов** (валидация не перемещает объекты),
- выдаёт issues уровня `Error/Warning/Info`,
- быстрый режим для частых вызовов и полный режим “перед bake”.

> `OnValidate` используется только как editor-триггер и вызывается Unity в редакторе при загрузке скрипта/изменениях в инспекторе и на разных стадиях работы редактора. :contentReference[oaicite:3]{index=3}  
> Поэтому тяжёлые проверки должны запускаться явной кнопкой или по запросу, а `OnValidate` — быть лёгким.

Типовые проверки:
- корректность углов и размера (10×20 в допуске),
- корректность `SafetyInset`,
- базы:
  - размер (2×3) или допустимый override,
  - footprint внутри bounds,
  - отсутствие пересечений и соблюдение минимальных дистанций,
- колонны:
  - footprint внутри bounds,
  - соблюдение дистанций (если задано).

---

## SceneView Hard-Placement Tool (уровень “жёстко”)

Это главный UX-акцент: **инструмент не просто ругается, а физически не даёт поставить неправильно**.

Поведение:
- при перемещении углов/баз/колонн:
  - позиция clamped в допустимую область,
  - учитывается **полный footprint**, а не только pivot,
  - показывается live-feedback (зелёный/красный контур + метка причины: clamped/pushed).
- при перемещении блокаута (детей `ArenaBlockoutRoot`):
  - перемещения также clamped границами арены,
  - колонны игнорируются (блокаут может “ехать” вокруг колонн — это дизайнерский выбор).

---

## Inspector UX

### ArenaSceneBindingsEditor
Отображает:
- summary профиля,
- вычисленные bounds,
- последний `ValidationReport`.

Кнопки:
- `Validate Now (Full)` — прогон полной валидации.
- `Apply Layout` — автоплейсмент баз/колонн согласно профилю.
- `Bake Arena Prefab…` — запуск bake (только если нет validation errors).

### Marker Editors
Показывают computed footprint и “effective” значения (с учётом профиля/override), чтобы дизайнер видел последствия настроек.

---

## Baking Workflow (Authoring → Runtime Prefab)

Цель: получить prefab, который:
- содержит **только** runtime-данные и блокаут,
- не содержит authoring-компонентов, editor-инструментов, биндингов, gizmos.

Что делает `ArenaBaker`:
1. Запускает **full validation** и прерывает bake при наличии `Error`.
2. Создаёт временный runtime-root.
3. Добавляет `ArenaRuntimeData`:
   - bounds,
   - список баз (pos/size/team/slot),
   - список колонн (pos/footprint).
4. Копирует блокаут-геометрию из `ArenaBlockoutRoot`.
5. Добавляет запечённые:
   - пол (plane),
   - inward-facing стены (например 3м высотой),
   - материалы пола/стен берутся из bindings (если назначены).
6. Сохраняет результат в prefab asset.

> Основа bake — `PrefabUtility.SaveAsPrefabAsset`, который сохраняет prefab asset из scene GameObject-корня без изменения входных объектов. :contentReference[oaicite:4]{index=4}

---

## Где смотреть код (ориентиры)

> Названия папок могут отличаться — ориентируйтесь по классам.

### Authoring / Tools (Editor-only)
- `ArenaSceneBindings` + editor:
  - `ArenaSceneBindingsEditor`
- SceneView tool:
  - классы, использующие `UnityEditor.Handles` / `PositionHandle`. :contentReference[oaicite:5]{index=5}
- Bake:
  - `ArenaBaker` (editor only)
- Маркеры:
  - `ArenaCornerMarker`, `ArenaSpawnBaseMarker`, `ArenaTrackingColumnMarker`, `ArenaBlockoutRoot`
- Валидация:
  - `ArenaValidation`, `ValidationReport`, валидаторы правил

### Runtime (в prefab)
- `ArenaRuntimeData` + структуры `SpawnBaseRuntimeInfo`, `ColumnRuntimeInfo`

---

## Сценарий работы дизайнера (коротко)

1. Выбрать/создать `ArenaProfile` asset и настроить правила.
2. В authoring-сцене:
   - назначить профиль в `ArenaSceneBindings`,
   - назначить `CornerA/CornerB`,
   - заполнить spawn bases,
   - (опционально) назначить колонны, если venue-специфично,
   - поместить блокаут-геометрию под `ArenaBlockoutRoot`.
3. Двигать маркеры и блокаут: SceneView tool не даст вылезти за bounds.
4. `Validate Now (Full)` до отсутствия `Error`.
5. `Bake Arena Prefab…`
6. В runtime-сцене использовать только запечённый prefab (`ArenaRuntimeData` + блокаут).

---

## Used Materials / References

Ниже — список материалов, которые использовались как основа для решений по flow/cover/VR-специфике.  
**Здесь оставлены места для дополнительных ссылок и заметок.**

- **Valve – Level Flow**  
  https://developer.valvesoftware.com/wiki/Level_Flow  
  _[TODO: добавить короткую выжимку, какие правила применены в карте]_

- **Level Design Book – Cover (combat/cover)**  
  https://book.leveldesignbook.com/process/combat/cover  
  _[TODO: какие типы укрытий и дистанции использованы]_

- **BenB – Multiplayer Level Design (PDF)**  
  https://www.benb-design.net/Articles/benb_article02.pdf  
  _[TODO: какие принципы баланса/симметрии применены]_

- **VR locomotion / comfort best practices (Meta)**  
  (PDF) https://s3.amazonaws.com/arena-attachments/238441/2330603062c2e502c5c2ca40443c2fa4.pdf  
  (Short) https://developers.meta.com/horizon/design/locomotion-best-practices  
  _[TODO: какие comfort-ограничения учтены в ширинах/поворотах/flow]_

- **Level Design Book – Layout Flow**  
  https://book.leveldesignbook.com/process/layout/flow  
  _[TODO: как была построена логика трёх лейнов и ротейтов]_

- **Team Fortress Wiki – King of the Hill**  
  https://wiki.teamfortress.com/wiki/King_of_the_Hill  
  _[TODO: как идея “центр = ценность” повлияла на опциональные колонны/центр карты]_

- **Additional links / notes**  
  - _[TODO: ссылка + что дала при реализации]_  
  - _[TODO: ссылка + что дала при реализации]_  
