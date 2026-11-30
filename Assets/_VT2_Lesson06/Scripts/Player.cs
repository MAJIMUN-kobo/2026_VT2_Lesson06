using UnityEngine;

public class Player
{
    // === プロパティ
    public GameObject Shape { get; set; }
    public string Name { get; set; }


    /// <summary>
    /// コンストラクタ
    /// </summary>
    public Player(string objectName)
    {
        Debug.Log($"{objectName}を生成します。");

        // オブジェクト名を保存
        Name = objectName;
        
    }


    public void Start()
    {
        
    }


    public void Update()
    {
        
    }


    /// <summary>
    /// 見た目を作る
    /// </summary>
    public GameObject CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Shape.name = Name;
        Shape.AddComponent<Rigidbody>();

        return Shape;
    }


    /// <summary>
    /// データの破棄
    /// </summary>
    public void Death()
    {
        GameObject.Destroy(Shape.gameObject);
    }
}
