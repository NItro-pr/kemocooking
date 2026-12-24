# KemoCooking(仮)

## ゲーム企画



### システム


### フレーバー


### 言語・パッケージ

- Unity 6000.7.0f1(LTS)
- R3
- VContainer

### 命名規則等

#### コミット

Conventional Commitに従ってください。変更内容は日本語でOKです。

- feat: 新しい機能
- fix: バグの修正
- docs: ドキュメントのみの変更
- style: 空白、フォーマット、セミコロン追加など
- refactor: 仕様に影響がないコード改善(リファクタ)
- perf: パフォーマンス向上関連
- test: テスト関連
- chore: ビルド、補助ツール、ライブラリ関連

Ex. `feat:〇〇を追加`

#### ブランチ名

英語で書いてください。命名規則は以下の通り

- feature/	新機能追加
- fix/	不具合修正
- hotfix/	緊急修正（本番環境）
- refactor/	リファクタリング
- docs/	ドキュメント修正
- style/	コードスタイル・デザイン修正
- chore/	その他の微調整・環境設定

Ex. `feat/add-enemy`

#### PR

マージ済みのブランチは削除してください。

#### ブランチ運用ルール

- mainから新しいブランチを作成し、PRをmainに出す
- mainへの直pushはNG
  - Ruleでできないようにしています
- 作業用ブランチへのforce-pushは、そのブランチが他の人と共有されていなければ可
  - 自分しか作業していなければ過去改変してもいいです(ただしプロジェクトが壊れていないかの確認はしてください)
- マージが完了したブランチは削除する
  - どのブランチが使われているのか判別するためです


#### Issue


### コード規則

- Scriptについて
  - Assets/Scripts以下に書いてください
  - ここはアセンブリが別になっています
  - 詳しくはdocs/Assembly.mdを読んでください

#### MVVMについて

このプロジェクトでは、UIの処理をMVVM（Model・View・ViewModel）に分けています。
会話画面では、次のように役割を分担しています。

| 役割 | 担当する処理 | 例：会話画面での実装 |
| --- | --- | --- |
| Model | ゲームのデータやルールを扱う | [DialogueData](Assets/Scripts/UI/DialogueData.cs) が、話者と本文を持つ [DialogueLine](Assets/Scripts/UI/DialogueLine.cs) を会話順に保持する |
| View | ユーザーの操作を受け取り、画面を描画する | [TextUIView](Assets/Scripts/UI/TextUIView.cs) がクリックを受け取り、話者名や本文の表示、文字送りを行う |
| ViewModel | 操作に応じて画面の状態を更新し、Viewに公開する | [DialogueViewModel](Assets/Scripts/UI/DialogueViewModel.cs) が現在のセリフを `Current` で公開し、会話が終わると `null` にする |

たとえば、文字送り中にクリックすると、`TextUIView` がそのセリフを最後まで表示します。
全文が表示された状態でクリックすると、`DialogueViewModel.Next()` が次のセリフに進みます。
**文字送りの演出はViewで、次に表示するセリフの決定はViewModelで行ってください。**

ViewとViewModelの間では、R3を使って状態の変化を伝えます。
ViewModelは `ReactiveProperty<T>` を内部で更新し、Viewには `ReadOnlyReactiveProperty<T>` として公開します。
Viewは `Subscribe(Render)` で変更を受け取り、`.AddTo(this)` でViewの破棄時に購読を解除します。

#### VContainerについて

VContainerは、クラスが必要とするオブジェクトを外部から渡すための仕組み（依存性注入、DI）です。
各シーンの `LifetimeScope` の `Configure()` で、どのクラスを生成し、どのインスタンスを共有するかを登録します。

たとえば、メニューのテストシーンでは [MenuUITestLifeTimeScope](Assets/Scripts/LifetimeScopes/MenuUITestLifeTimeScope.cs) で次の3つを登録しています。

```csharp
builder.Register<MenuViewModel>(Lifetime.Scoped);
builder.RegisterComponentInHierarchy<MenuView>();
builder.RegisterEntryPoint<MenuUITestEntryPoint>(Lifetime.Scoped);
```

- `Register` で登録した `MenuViewModel` は、`Lifetime.Scoped` を指定しているため、同じスコープ内で1つのインスタンスを共有します。
- `RegisterComponentInHierarchy` でシーン上の [MenuView](Assets/Scripts/UI/Menu/MenuView.cs) を登録します。VContainerは `[Inject]` を付けた `Construct()` にViewModelを渡します。
- `RegisterEntryPoint` で登録した [MenuUITestEntryPoint](Assets/Scripts/EntryPoints/MenuUITestEntryPoint.cs) は、コンストラクタでViewModelを受け取ります。`ITickable.Tick()` で毎フレーム `UI/Cancel` の入力を確認し、押されたら `Back()` を呼びます。

たとえば、設定ボタンを押すと、`MenuView` が [MenuViewModel](Assets/Scripts/UI/Menu/MenuViewModel.cs) の `OpenSettings()` を呼びます。
そこでキャンセルすると、`MenuUITestEntryPoint` が同じViewModelの `Back()` を呼び、`CurrentPage` が `Settings` から `Main` に戻ります。
ViewとEntryPointで状態を共有するため、ViewModelはそれぞれで `new` せず、VContainerから受け取ってください。

会話画面のように既存のアセットを使う場合は、[TextUITestLifetimeScope](Assets/Scripts/LifetimeScopes/TextUITestLifetimeScope.cs) のInspectorで `Dialogue Data` を指定し、`builder.RegisterInstance(dialogueData)` で登録します。
[DialogueTestEntryPoint](Assets/Scripts/EntryPoints/DialogueTestEntryPoint.cs) は `IStartable.Start()` で `viewModel.Show(dialogueData.Lines)` を呼び、会話を開始します。
