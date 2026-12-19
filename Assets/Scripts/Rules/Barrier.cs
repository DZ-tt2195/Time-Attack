using UnityEngine;

public class Barrier : Rule
{
    [SerializeField] Vector2 startingScale;
    [SerializeField] float spinRange;
    [SerializeField] Transform obj;
    float timePassed;
    float spinSpeed;
    protected override void Awake()
    {
        base.Awake();
        ActivateRule();
    }
    protected override void ActivateRule()
    {
        timePassed = 0f;
        spinSpeed = Random.Range(spinRange, spinRange*4);
        spinSpeed *= Random.Range(0, 2) == 0 ? 1 : -1;
        obj.localScale = startingScale;
        this.transform.position = Player.instance.transform.position;
    }
    protected override void EveryFrame()
    {
        obj.Rotate(new Vector3(0, 0, spinSpeed*Time.deltaTime));
        timePassed+=Time.deltaTime;
        obj.transform.localScale = Vector2.Lerp(startingScale, Vector2.zero, (timePassed/GetTime));
    }
}