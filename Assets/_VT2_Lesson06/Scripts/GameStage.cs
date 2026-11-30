using UnityEngine;

/// <summary>
/// ゲームステージクラス
/// ---------------------------
/// </summary>
public class GameStage
{
    // === プロパティ ===
    public GameObject Shape { get; set; }
    public string Name { get; set; }


    /// <summary>
    /// コンストラクタ
    /// -------------------------------
    /// インスタンス化する際に呼ばれるメンバー
    /// === 書き方 ===
    /// アクセス修飾子 クラス名(仮引数){  処理;  }
    /// </summary>
    public GameStage(string objectName)
    {
        Debug.Log($"{objectName} を生成します。");

        // オブジェクト名の設定
        Name = objectName;
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    public void Update()
    {
        Shape.transform.position += Vector3.right * Time.deltaTime;
    }


    /// <summary>
    /// 見た目を作る
    /// </summary>
    public GameObject CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Plane);
        Shape.name = Name;

        return Shape;
    }

}
