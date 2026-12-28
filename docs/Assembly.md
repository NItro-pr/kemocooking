# アセンブリに関するヒント

## アセンブリとは
- `Assets/Scripts/Scripts.asmdef` により、`Assets/Scripts/` 以下のコードは `Scripts` という独立したアセンブリ（DLL）としてコンパイルされます。
- 変更したアセンブリだけが再コンパイルされるので、コンパイル待ちが短くなります。
- Null許容参照型などのオプションを有効化する際も、アセンブリ配下のコードだけに適用されるので、既存のコードに影響しません。

## 注意点
- **パッケージは参照を追加しないと使えません。** 現在の参照先は UniTask / R3.Unity / VContainer / Cinemachine / TextMeshPro の5つです。
  - 例: Input System を使うなら、`Scripts.asmdef` の Inspector で「Assembly Definition References」に `Unity.InputSystem` を追加してください。
  - `using` を書いても「型が見つからない（CS0246）」と出たら、まず参照漏れを疑ってください。
- `Assets/Scripts/` の**外**（例: `Assets/` 直下）に置いたスクリプトは `Assembly-CSharp` 側になります。`Assembly-CSharp` から `Scripts` は参照できますが、**逆（`Scripts` から外のコード）は参照できません**。新しいスクリプトは `Assets/Scripts/` 以下に置きましょう。
- Editor 専用コード（`UnityEditor` を使うもの）は別途 `Editor` フォルダ＋ Editor 専用 asmdef を用意しないとビルド時にエラーになります。
- asmdef 同士の循環参照はできません。今後アセンブリを分割するときは依存の向きを一方通行にしてください。
  - ~~多分アセンブリ分割はしないので気にしなくても構いません。~~ されました。気にしてください。

## ヒント
- 参照の追加は Inspector から行います。
  1. Project ウィンドウで `Assets/Scripts/Scripts`（パズルのピースのようなアイコン）をクリックして選択します。
  2. Inspector の「Assembly Definition References」欄の右下にある「＋」を押して、空の行を追加します。
  3. 追加した行の右端にある丸いボタンを押し、表示された一覧から使いたいアセンブリ（例: `Unity.InputSystem`）を選びます。
  4. Inspector の一番下にある「Apply」を押すと反映され、再コンパイルが始まります。
- 不要な参照は、行を選んで「－」で削除し、「Apply」を押します。
- 変更したら `Scripts.asmdef` と `Scripts.asmdef.meta` を両方コミットしてください。
