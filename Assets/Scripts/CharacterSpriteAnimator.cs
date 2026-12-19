using UnityEngine;

// 4방향 걷기 애니메이션 (Animator 없이 코드로 스프라이트를 바꿈)
// Resources/Characters/Detective 폴더의 down_0~2, left_0~2, right_0~2, up_0~2 를 자동으로 불러옴
[RequireComponent(typeof(SpriteRenderer))]
public class CharacterSpriteAnimator : MonoBehaviour
{
    [SerializeField] private string spriteFolder = "Characters/Detective";
    [SerializeField] private float framesPerSecond = 8f;

    private static readonly string[] dirNames = { "down", "left", "right", "up" };
    private static readonly int[] walkCycle = { 1, 0, 2, 0 }; // 왼발 - 서기 - 오른발 - 서기

    private SpriteRenderer sr;
    private Player player;
    private readonly Sprite[][] frames = new Sprite[4][];

    private int dir;          // 0 아래, 1 왼쪽, 2 오른쪽, 3 위
    private float timer;
    private int cycleIndex;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        player = GetComponentInParent<Player>();

        for (int d = 0; d < 4; d++)
        {
            frames[d] = new Sprite[3];
            for (int f = 0; f < 3; f++)
            {
                string path = $"{spriteFolder}/{dirNames[d]}_{f}";
                frames[d][f] = Resources.Load<Sprite>(path);
                if (frames[d][f] == null)
                    Debug.LogWarning($"스프라이트를 찾을 수 없음: Resources/{path}");
            }
        }

        sr.sprite = frames[0][0];
    }

    private void Update()
    {
        Vector2 input = player != null ? player.moveInput : Vector2.zero;
        bool moving = input.sqrMagnitude > 0.01f;

        if (moving)
        {
            // 더 크게 눌린 축으로 바라보는 방향 결정
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
                dir = input.x < 0 ? 1 : 2;
            else
                dir = input.y < 0 ? 0 : 3;

            timer += Time.deltaTime;
            float frameTime = 1f / framesPerSecond;
            if (timer >= frameTime)
            {
                timer -= frameTime;
                cycleIndex = (cycleIndex + 1) % walkCycle.Length;
            }

            sr.sprite = frames[dir][walkCycle[cycleIndex]];
        }
        else
        {
            timer = 0f;
            cycleIndex = 0;
            sr.sprite = frames[dir][0]; // 마지막 방향을 보고 서 있기
        }
    }
}
