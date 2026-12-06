// Namespace: 
internal class <Module> // TypeDefIndex: 7952
{}

// Namespace: 
public class Joystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler // TypeDefIndex: 7953
{
	// Fields
	[SerializeField]
	private float handleRange; // 0x18
	[SerializeField]
	private float deadZone; // 0x1C
	[SerializeField]
	private AxisOptions axisOptions; // 0x20
	[SerializeField]
	private bool snapX; // 0x24
	[SerializeField]
	private bool snapY; // 0x25
	[SerializeField]
	protected RectTransform background; // 0x28
	[SerializeField]
	private RectTransform handle; // 0x30
	private RectTransform baseRect; // 0x38
	private Canvas canvas; // 0x40
	private Camera cam; // 0x48
	private Vector2 input; // 0x50

	// Properties
	public float Horizontal { get; }
	public float Vertical { get; }
	public Vector2 Direction { get; }
	public float HandleRange { get; set; }
	public float DeadZone { get; set; }
	public AxisOptions AxisOptions { get; set; }
	public bool SnapX { get; set; }
	public bool SnapY { get; set; }

	// Methods

	// RVA: 0x9FB320 Offset: 0x9FB320 VA: 0x9FB320
	public float get_Horizontal() { }

	// RVA: 0x9FB508 Offset: 0x9FB508 VA: 0x9FB508
	public float get_Vertical() { }

	// RVA: 0x9FB520 Offset: 0x9FB520 VA: 0x9FB520
	public Vector2 get_Direction() { }

	// RVA: 0x9FB57C Offset: 0x9FB57C VA: 0x9FB57C
	public float get_HandleRange() { }

	// RVA: 0x9FB584 Offset: 0x9FB584 VA: 0x9FB584
	public void set_HandleRange(float value) { }

	// RVA: 0x9FB590 Offset: 0x9FB590 VA: 0x9FB590
	public float get_DeadZone() { }

	// RVA: 0x9FB598 Offset: 0x9FB598 VA: 0x9FB598
	public void set_DeadZone(float value) { }

	// RVA: 0x9FB5A4 Offset: 0x9FB5A4 VA: 0x9FB5A4
	public AxisOptions get_AxisOptions() { }

	// RVA: 0x9FB5A8 Offset: 0x9FB5A8 VA: 0x9FB5A8
	public void set_AxisOptions(AxisOptions value) { }

	// RVA: 0x9FB5B0 Offset: 0x9FB5B0 VA: 0x9FB5B0
	public bool get_SnapX() { }

	// RVA: 0x9FB5B8 Offset: 0x9FB5B8 VA: 0x9FB5B8
	public void set_SnapX(bool value) { }

	// RVA: 0x9FB5C4 Offset: 0x9FB5C4 VA: 0x9FB5C4
	public bool get_SnapY() { }

	// RVA: 0x9FB5CC Offset: 0x9FB5CC VA: 0x9FB5CC
	public void set_SnapY(bool value) { }

	// RVA: 0x9FB5D8 Offset: 0x9FB5D8 VA: 0x9FB5D8 Slot: 7
	protected virtual void Start() { }

	// RVA: 0x9FB75C Offset: 0x9FB75C VA: 0x9FB75C Slot: 8
	public virtual void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x9FB760 Offset: 0x9FB760 VA: 0x9FB760 Slot: 5
	public void OnDrag(PointerEventData eventData) { }

	// RVA: 0x9FBA44 Offset: 0x9FBA44 VA: 0x9FBA44 Slot: 9
	protected virtual void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam) { }

	// RVA: 0x9FBA20 Offset: 0x9FBA20 VA: 0x9FBA20
	private void FormatInput() { }

	// RVA: 0x9FB338 Offset: 0x9FB338 VA: 0x9FB338
	private float SnapFloat(float value, AxisOptions snapAxis) { }

	// RVA: 0x9FBAB4 Offset: 0x9FBAB4 VA: 0x9FBAB4 Slot: 10
	public virtual void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x9FBB1C Offset: 0x9FBB1C VA: 0x9FBB1C
	protected Vector2 ScreenPointToAnchoredPosition(Vector2 screenPosition) { }

	// RVA: 0x9FBCB4 Offset: 0x9FBCB4 VA: 0x9FBCB4
	private void OnDisable() { }

	// RVA: 0x9FBD1C Offset: 0x9FBD1C VA: 0x9FBD1C
	public void .ctor() { }
}

// Namespace: 
public enum AxisOptions // TypeDefIndex: 7954
{
	// Fields
	public int value__; // 0x0
	public const AxisOptions Both = 0;
	public const AxisOptions Horizontal = 1;
	public const AxisOptions Vertical = 2;
}

// Namespace: 
public class DynamicJoystick : Joystick // TypeDefIndex: 7955
{
	// Fields
	[SerializeField]
	private float moveThreshold; // 0x58

	// Properties
	public float MoveThreshold { get; set; }

	// Methods

	// RVA: 0x9FBD7C Offset: 0x9FBD7C VA: 0x9FBD7C
	public float get_MoveThreshold() { }

	// RVA: 0x9FBD84 Offset: 0x9FBD84 VA: 0x9FBD84
	public void set_MoveThreshold(float value) { }

	// RVA: 0x9FBD90 Offset: 0x9FBD90 VA: 0x9FBD90 Slot: 7
	protected override void Start() { }

	// RVA: 0x9FBDD0 Offset: 0x9FBDD0 VA: 0x9FBDD0 Slot: 8
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x9FBE38 Offset: 0x9FBE38 VA: 0x9FBE38 Slot: 10
	public override void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x9FBE70 Offset: 0x9FBE70 VA: 0x9FBE70 Slot: 9
	protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam) { }

	// RVA: 0x9FBF08 Offset: 0x9FBF08 VA: 0x9FBF08
	public void .ctor() { }
}

// Namespace: 
public class FixedJoystick : Joystick // TypeDefIndex: 7956
{
	// Methods

	// RVA: 0x9FBF14 Offset: 0x9FBF14 VA: 0x9FBF14
	public void .ctor() { }
}

// Namespace: 
public class FloatingJoystick : Joystick // TypeDefIndex: 7957
{
	// Methods

	// RVA: 0x9FBF18 Offset: 0x9FBF18 VA: 0x9FBF18 Slot: 7
	protected override void Start() { }

	// RVA: 0x9FBF4C Offset: 0x9FBF4C VA: 0x9FBF4C Slot: 8
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x9FBFB4 Offset: 0x9FBFB4 VA: 0x9FBFB4 Slot: 10
	public override void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x9FBFEC Offset: 0x9FBFEC VA: 0x9FBFEC
	public void .ctor() { }
}

// Namespace: 
public class VariableJoystick : Joystick // TypeDefIndex: 7958
{
	// Fields
	[SerializeField]
	private float moveThreshold; // 0x58
	[SerializeField]
	private JoystickType joystickType; // 0x5C
	private Vector2 fixedPosition; // 0x60

	// Properties
	public float MoveThreshold { get; set; }

	// Methods

	// RVA: 0x9FBFF0 Offset: 0x9FBFF0 VA: 0x9FBFF0
	public float get_MoveThreshold() { }

	// RVA: 0x9FBFF8 Offset: 0x9FBFF8 VA: 0x9FBFF8
	public void set_MoveThreshold(float value) { }

	// RVA: 0x9FC004 Offset: 0x9FC004 VA: 0x9FC004
	public void SetMode(JoystickType joystickType) { }

	// RVA: 0x9FC068 Offset: 0x9FC068 VA: 0x9FC068 Slot: 7
	protected override void Start() { }

	// RVA: 0x9FC09C Offset: 0x9FC09C VA: 0x9FC09C Slot: 8
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x9FC110 Offset: 0x9FC110 VA: 0x9FC110 Slot: 10
	public override void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x9FC150 Offset: 0x9FC150 VA: 0x9FC150 Slot: 9
	protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam) { }

	// RVA: 0x9FC1F4 Offset: 0x9FC1F4 VA: 0x9FC1F4
	public void .ctor() { }
}

// Namespace: 
public enum JoystickType // TypeDefIndex: 7959
{
	// Fields
	public int value__; // 0x0
	public const JoystickType Fixed = 0;
	public const JoystickType Floating = 1;
	public const JoystickType Dynamic = 2;
}

// Namespace: 
[CompilerGenerated]
private sealed class AdsInitializer.<ReLoadCo>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7960
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AdsInitializer <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x9FC3AC Offset: 0x9FC3AC VA: 0x9FC3AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x9FC804 Offset: 0x9FC804 VA: 0x9FC804 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x9FC808 Offset: 0x9FC808 VA: 0x9FC808 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x9FC8BC Offset: 0x9FC8BC VA: 0x9FC8BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x9FC8C4 Offset: 0x9FC8C4 VA: 0x9FC8C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x9FC904 Offset: 0x9FC904 VA: 0x9FC904 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class AdsInitializer : MonoBehaviour, IUnityAdsInitializationListener // TypeDefIndex: 7961
{
	// Fields
	[SerializeField]
	private string _androidGameId; // 0x18
	[SerializeField]
	private string _iOSGameId; // 0x20
	[SerializeField]
	private bool _testMode; // 0x28
	private string _gameId; // 0x30
	[SerializeField]
	private InterstitialAd InterstitialAd; // 0x38
	[SerializeField]
	private RewardAds RewardAds; // 0x40
	public static AdsInitializer instance; // 0x0
	public bool inited; // 0x48

	// Methods

	// RVA: 0x9FC250 Offset: 0x9FC250 VA: 0x9FC250
	private void Start() { }

	[IteratorStateMachine(typeof(AdsInitializer.<ReLoadCo>d__9))]
	// RVA: 0x9FC338 Offset: 0x9FC338 VA: 0x9FC338
	private IEnumerator ReLoadCo() { }

	// RVA: 0x9FC3D4 Offset: 0x9FC3D4 VA: 0x9FC3D4
	public void InitializeAds() { }

	// RVA: 0x9FC4C8 Offset: 0x9FC4C8 VA: 0x9FC4C8
	private void Update() { }

	// RVA: 0x9FC5C8 Offset: 0x9FC5C8 VA: 0x9FC5C8 Slot: 4
	public void OnInitializationComplete() { }

	// RVA: 0x9FC698 Offset: 0x9FC698 VA: 0x9FC698 Slot: 5
	public void OnInitializationFailed(UnityAdsInitializationError error, string message) { }

	// RVA: 0x9FC7F4 Offset: 0x9FC7F4 VA: 0x9FC7F4
	public void .ctor() { }
}

// Namespace: 
public class AttackPoint : MonoBehaviour // TypeDefIndex: 7962
{
	// Fields
	public GameObject hitFx; // 0x18
	public GameObject haikaiFx; // 0x20
	public Collider2D col; // 0x28
	private bool attacked; // 0x30
	public bool isHakai; // 0x31
	public float haikaiRate; // 0x34

	// Methods

	// RVA: 0x9FC90C Offset: 0x9FC90C VA: 0x9FC90C
	public void ResetAttackPoint() { }

	// RVA: 0x9FC914 Offset: 0x9FC914 VA: 0x9FC914
	public void TurnColOff() { }

	// RVA: 0x9FC970 Offset: 0x9FC970 VA: 0x9FC970
	public bool GetAttacked() { }

	// RVA: 0x9FC978 Offset: 0x9FC978 VA: 0x9FC978
	public void ConfirmAttacked() { }

	// RVA: 0x9FCD94 Offset: 0x9FCD94 VA: 0x9FCD94
	public void .ctor() { }
}

// Namespace: 
public class AudioManager : MonoBehaviour // TypeDefIndex: 7963
{
	// Fields
	public static AudioManager instance; // 0x0
	[SerializeField]
	private AudioSource mainMenu; // 0x18
	[SerializeField]
	private AudioSource levelMusic; // 0x20
	[SerializeField]
	private AudioSource winMusic; // 0x28
	[SerializeField]
	private AudioSource[] sfxs; // 0x30
	public AudioMixer mainMixer; // 0x38
	public float musicOn; // 0x40
	public float musicOff; // 0x44
	public float sfxOn; // 0x48
	public float sfxOff; // 0x4C
	private bool musicMute; // 0x50
	private bool sfxMute; // 0x51
	public string sfx; // 0x58
	public string music; // 0x60

	// Methods

	// RVA: 0x9FCD9C Offset: 0x9FCD9C VA: 0x9FCD9C
	private void Start() { }

	// RVA: 0x9FCEAC Offset: 0x9FCEAC VA: 0x9FCEAC
	public void StartFunc() { }

	// RVA: 0x9FCFBC Offset: 0x9FCFBC VA: 0x9FCFBC
	public void PlayMainMenuMusic() { }

	// RVA: 0x9FCFFC Offset: 0x9FCFFC VA: 0x9FCFFC
	public void PlayLevelMusic() { }

	// RVA: 0x9FD058 Offset: 0x9FD058 VA: 0x9FD058
	public void PlayWinMusic() { }

	// RVA: 0x9FD098 Offset: 0x9FD098 VA: 0x9FD098
	public void PlaySFX(int number) { }

	// RVA: 0x9FD128 Offset: 0x9FD128 VA: 0x9FD128
	public void StopSFX(int number) { }

	// RVA: 0x9FD374 Offset: 0x9FD374 VA: 0x9FD374
	public void FotceStopSFX(int number) { }

	// RVA: 0x9FD3C4 Offset: 0x9FD3C4 VA: 0x9FD3C4
	public void PlaySFXAdjusted(int number) { }

	// RVA: 0x9FD4A4 Offset: 0x9FD4A4 VA: 0x9FD4A4
	public void MusicMuteUnMute() { }

	// RVA: 0x9FD4EC Offset: 0x9FD4EC VA: 0x9FD4EC
	public void SFXMuteUnMute() { }

	// RVA: 0x9FD544 Offset: 0x9FD544 VA: 0x9FD544
	public bool CheckMusicMute() { }

	// RVA: 0x9FD54C Offset: 0x9FD54C VA: 0x9FD54C
	public bool CheckSFXMute() { }

	// RVA: 0x9FD554 Offset: 0x9FD554 VA: 0x9FD554
	public void .ctor() { }
}

// Namespace: 
public class BloodStage : MonoBehaviour // TypeDefIndex: 7964
{
	// Fields
	public float period; // 0x18
	public float counter; // 0x1C
	public BoxCollider2D boxCollider; // 0x20

	// Methods

	// RVA: 0x9FD55C Offset: 0x9FD55C VA: 0x9FD55C
	private void Update() { }

	// RVA: 0x9FD5B0 Offset: 0x9FD5B0 VA: 0x9FD5B0
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0x9FD6A8 Offset: 0x9FD6A8 VA: 0x9FD6A8
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class CameraController.<EndCo>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7965
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CameraController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x9FDF04 Offset: 0x9FDF04 VA: 0x9FDF04
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x9FDF40 Offset: 0x9FDF40 VA: 0x9FDF40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x9FDF44 Offset: 0x9FDF44 VA: 0x9FDF44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x9FE520 Offset: 0x9FE520 VA: 0x9FE520 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x9FE528 Offset: 0x9FE528 VA: 0x9FE528 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x9FE568 Offset: 0x9FE568 VA: 0x9FE568 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class CameraController : MonoBehaviour // TypeDefIndex: 7966
{
	// Fields
	public static CameraController instance; // 0x0
	private GameObject player; // 0x18
	private GameObject enemy; // 0x20
	private float startDistance; // 0x28
	private float currentDistance; // 0x2C
	public float maxOthor; // 0x30
	public float minOthor; // 0x34
	public Camera mainCam; // 0x38
	private float halfHeight; // 0x40
	private float halfWidth; // 0x44
	public BoxCollider2D boundBox; // 0x48
	private bool ended; // 0x50

	// Methods

	// RVA: 0x9FD6BC Offset: 0x9FD6BC VA: 0x9FD6BC
	private void Awake() { }

	// RVA: 0x9FD714 Offset: 0x9FD714 VA: 0x9FD714
	private void Start() { }

	// RVA: 0x9FD8D8 Offset: 0x9FD8D8 VA: 0x9FD8D8
	public void SetPlayer(GameObject newPlayer) { }

	// RVA: 0x9FD8E0 Offset: 0x9FD8E0 VA: 0x9FD8E0
	private void LateUpdate() { }

	// RVA: 0x9FDE70 Offset: 0x9FDE70 VA: 0x9FDE70
	public void End_Cam() { }

	[IteratorStateMachine(typeof(CameraController.<EndCo>d__17))]
	// RVA: 0x9FDE90 Offset: 0x9FDE90 VA: 0x9FDE90
	private IEnumerator EndCo() { }

	// RVA: 0x9FDF2C Offset: 0x9FDF2C VA: 0x9FDF2C
	public void .ctor() { }
}

// Namespace: 
public class CharFrame : MonoBehaviour // TypeDefIndex: 7967
{
	// Methods

	// RVA: 0x9FE570 Offset: 0x9FE570 VA: 0x9FE570
	private void Start() { }

	// RVA: 0x9FE638 Offset: 0x9FE638 VA: 0x9FE638
	public void .ctor() { }
}

// Namespace: 
private enum CollisonManager.SkillColSkill // TypeDefIndex: 7968
{
	// Fields
	public int value__; // 0x0
	public const CollisonManager.SkillColSkill NONE = 0;
	public const CollisonManager.SkillColSkill AttackPoint = 1;
	public const CollisonManager.SkillColSkill KnockDownPoint = 2;
	public const CollisonManager.SkillColSkill FireBall = 3;
	public const CollisonManager.SkillColSkill Stun = 4;
	public const CollisonManager.SkillColSkill SpecialSkill = 5;
	public const CollisonManager.SkillColSkill Kame = 6;
	public const CollisonManager.SkillColSkill Shield = 7;
}

// Namespace: 
public class CollisonManager : MonoBehaviour // TypeDefIndex: 7969
{
	// Fields
	public static CollisonManager instance; // 0x0

	// Methods

	// RVA: 0x9FE640 Offset: 0x9FE640 VA: 0x9FE640
	private void Awake() { }

	// RVA: 0x9FE698 Offset: 0x9FE698 VA: 0x9FE698
	public int GetEnumIndex(string skillTag) { }

	// RVA: 0x9FE7D4 Offset: 0x9FE7D4 VA: 0x9FE7D4
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatFunc.<SetMoveSpeedForATime>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7970
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatFunc <>4__this; // 0x20
	public Vector2 speedVec; // 0x28
	public float time; // 0x30
	private Vector2 <currentSpeed>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x9FEA74 Offset: 0x9FEA74 VA: 0x9FEA74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x9FEB18 Offset: 0x9FEB18 VA: 0x9FEB18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x9FEB1C Offset: 0x9FEB1C VA: 0x9FEB1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x9FEC10 Offset: 0x9FEC10 VA: 0x9FEC10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x9FEC18 Offset: 0x9FEC18 VA: 0x9FEC18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x9FEC58 Offset: 0x9FEC58 VA: 0x9FEC58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class CombatFunc : MonoBehaviour // TypeDefIndex: 7971
{
	// Fields
	public GameObject attackPoint; // 0x18
	public float moveSpeed; // 0x20
	public Color afterImageColor; // 0x24
	public float comboMaxTime; // 0x34
	public float prepareTime; // 0x38
	public Rigidbody2D theRB; // 0x40
	public SpriteRenderer tri; // 0x48

	// Methods

	// RVA: 0x9FE7DC Offset: 0x9FE7DC VA: 0x9FE7DC
	private void Start() { }

	[IteratorStateMachine(typeof(CombatFunc.<SetMoveSpeedForATime>d__8))]
	// RVA: 0x9FE9DC Offset: 0x9FE9DC VA: 0x9FE9DC
	private IEnumerator SetMoveSpeedForATime(float time, Vector2 speedVec) { }

	// RVA: 0x9FEA9C Offset: 0x9FEA9C VA: 0x9FEA9C
	public void SetHurt(bool isPunch, Rigidbody2D theRB, PlayerAnim anim, GameObject enemy) { }

	// RVA: 0x9FEAB8 Offset: 0x9FEAB8 VA: 0x9FEAB8
	public void SetKnockBack(bool isPunch, Rigidbody2D theRB, PlayerAnim anim, GameObject enemy) { }

	// RVA: 0x9FEAD4 Offset: 0x9FEAD4 VA: 0x9FEAD4
	public void CombatF_SetSpeedZero(Rigidbody2D theRB) { }

	// RVA: 0x9FEB04 Offset: 0x9FEB04 VA: 0x9FEB04
	public void .ctor() { }
}

// Namespace: 
public class CombatProps : MonoBehaviour // TypeDefIndex: 7972
{
	// Fields
	public static CombatProps instance; // 0x0
	public AnimationCurve[] animationCurves; // 0x18
	public LayerMask groundLayer; // 0x20
	[Header("KnockBack")]
	public float knockBackForce; // 0x24
	public float knockBackTime; // 0x28
	public int pointToKnockDown; // 0x2C
	[Header("Hurt")]
	public float hurtForce; // 0x30
	public float hurtTime; // 0x34
	public float hurtTimeScale; // 0x38
	[Header("After Image")]
	public float afterImageLifeTime; // 0x3C
	public float afterImageTimeBetween; // 0x40
	[Header("Limit")]
	public BoxCollider2D limitBox; // 0x48
	[Header("Limit")]
	public BoxCollider2D LBox; // 0x50
	[Header("Limit")]
	public BoxCollider2D RBox; // 0x58
	[Header("Limit")]
	public BoxCollider2D DBox; // 0x60
	[Header("Limit")]
	public BoxCollider2D UBox; // 0x68
	[Header("Slow")]
	public float slowTime; // 0x70
	public float slowScale; // 0x74
	private float slowCounter; // 0x78
	[Header("Jump")]
	public float jumpForce; // 0x7C
	public GameObject puDust; // 0x80
	[Header("Attack")]
	public float punchMinDisableTime; // 0x88
	[Header("Color")]
	public Color red; // 0x8C
	[Header("Color")]
	public Color green; // 0x9C

	// Methods

	// RVA: 0x9FEC60 Offset: 0x9FEC60 VA: 0x9FEC60
	private void Awake() { }

	// RVA: 0x9FECB8 Offset: 0x9FECB8 VA: 0x9FECB8
	private void Update() { }

	// RVA: 0x9FED1C Offset: 0x9FED1C VA: 0x9FED1C
	public void .ctor() { }
}

// Namespace: 
public class ControlBtn : MonoBehaviour // TypeDefIndex: 7973
{
	// Fields
	public Image a; // 0x18
	public float scale; // 0x20
	public float timeToScale; // 0x24
	private bool bigger; // 0x28

	// Methods

	// RVA: 0x9FED4C Offset: 0x9FED4C VA: 0x9FED4C
	private void Start() { }

	// RVA: 0x9FED50 Offset: 0x9FED50 VA: 0x9FED50
	private void FixedUpdate() { }

	// RVA: 0x9FEEAC Offset: 0x9FEEAC VA: 0x9FEEAC
	public void BtnClick() { }

	// RVA: 0x9FEEB8 Offset: 0x9FEEB8 VA: 0x9FEEB8
	public void BtnUp() { }

	// RVA: 0x9FEEC0 Offset: 0x9FEEC0 VA: 0x9FEEC0
	public void .ctor() { }
}

// Namespace: 
public class ControlWithAnimator : StateMachineBehaviour // TypeDefIndex: 7974
{
	// Methods

	// RVA: 0x9FEED4 Offset: 0x9FEED4 VA: 0x9FEED4 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x9FEF3C Offset: 0x9FEF3C VA: 0x9FEF3C Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x9FEFA4 Offset: 0x9FEFA4 VA: 0x9FEFA4
	public void .ctor() { }
}

// Namespace: 
public class DamageInfo : MonoBehaviour // TypeDefIndex: 7975
{
	// Fields
	public int damage; // 0x18
	public int fxDamage; // 0x1C

	// Methods

	// RVA: 0x9FEFAC Offset: 0x9FEFAC VA: 0x9FEFAC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class Data // TypeDefIndex: 7976
{
	// Fields
	public int coins; // 0x10
	public int keys; // 0x14
	public Dictionary<string, bool> keyValuePairs; // 0x18
	public Dictionary<string, bool> unlocked; // 0x20
	public Dictionary<string, bool> notUnlockYet; // 0x28
	public bool claimed; // 0x30
	public string lastDay; // 0x38
	public bool startedBF; // 0x40
	public int sCounter; // 0x44
	public int[] fighters1; // 0x48
	public int[] fighters2; // 0x50
	public int[] fighters3; // 0x58
	public int winner; // 0x60

	// Methods

	// RVA: 0x9FEFB4 Offset: 0x9FEFB4 VA: 0x9FEFB4
	public void .ctor(GetData saveNload) { }
}

// Namespace: 
public class DestroyOverTime : MonoBehaviour // TypeDefIndex: 7977
{
	// Fields
	public float timeToDestroy; // 0x18
	public bool notByTime; // 0x1C

	// Methods

	// RVA: 0x9FF1D8 Offset: 0x9FF1D8 VA: 0x9FF1D8
	private void Start() { }

	// RVA: 0x9FF26C Offset: 0x9FF26C VA: 0x9FF26C
	public void DestroyNow() { }

	// RVA: 0x9FF2D8 Offset: 0x9FF2D8 VA: 0x9FF2D8
	public void .ctor() { }
}

// Namespace: 
public class DisableAnim : StateMachineBehaviour // TypeDefIndex: 7978
{
	// Methods

	// RVA: 0x9FF2E0 Offset: 0x9FF2E0 VA: 0x9FF2E0 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x9FF388 Offset: 0x9FF388 VA: 0x9FF388
	public void .ctor() { }
}

// Namespace: 
public class DisableColWhenCol : MonoBehaviour // TypeDefIndex: 7979
{
	// Fields
	public Collider2D col; // 0x18

	// Methods

	// RVA: 0x9FF390 Offset: 0x9FF390 VA: 0x9FF390
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0x9FF55C Offset: 0x9FF55C VA: 0x9FF55C
	public void .ctor() { }
}

// Namespace: 
public class DisableIfActive : StateMachineBehaviour // TypeDefIndex: 7980
{
	// Methods

	// RVA: 0x9FF564 Offset: 0x9FF564 VA: 0x9FF564 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x9FF5CC Offset: 0x9FF5CC VA: 0x9FF5CC Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x9FF634 Offset: 0x9FF634 VA: 0x9FF634
	public void .ctor() { }
}

// Namespace: 
private enum EnemyAI.AttackTrigger // TypeDefIndex: 7981
{
	// Fields
	public int value__; // 0x0
	public const EnemyAI.AttackTrigger NONE = 0;
	public const EnemyAI.AttackTrigger ATTACK1_1 = 1;
	public const EnemyAI.AttackTrigger ATTACK1_2 = 2;
	public const EnemyAI.AttackTrigger ATTACK1_3 = 3;
	public const EnemyAI.AttackTrigger ATTACK1_4 = 4;
}

// Namespace: 
private enum EnemyAI.State // TypeDefIndex: 7982
{
	// Fields
	public int value__; // 0x0
	public const EnemyAI.State NONE = 0;
	public const EnemyAI.State ATTACK = 1;
	public const EnemyAI.State DASH = 2;
	public const EnemyAI.State SKILL2 = 3;
	public const EnemyAI.State SKILL3 = 4;
	public const EnemyAI.State POWERUP = 5;
	public const EnemyAI.State KAME = 6;
	public const EnemyAI.State MOVE = 7;
	public const EnemyAI.State NumberOfTypes = 8;
}

// Namespace: 
[CompilerGenerated]
private sealed class EnemyAI.<SetMoveSpeedForATime>d__86 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7983
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public EnemyAI <>4__this; // 0x20
	public Vector2 speedVec; // 0x28
	public float time; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA04DE0 Offset: 0xA04DE0 VA: 0xA04DE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA04F6C Offset: 0xA04F6C VA: 0xA04F6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA04F70 Offset: 0xA04F70 VA: 0xA04F70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA05040 Offset: 0xA05040 VA: 0xA05040 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA05048 Offset: 0xA05048 VA: 0xA05048 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA05088 Offset: 0xA05088 VA: 0xA05088 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class EnemyAI : MonoBehaviour // TypeDefIndex: 7984
{
	// Fields
	public static EnemyAI instance; // 0x0
	public bool isTraining; // 0x18
	public int hard; // 0x1C
	private float comboMaxTime; // 0x20
	private float comboCounter; // 0x24
	private float apCounter; // 0x28
	private float attackCounter; // 0x2C
	private float punchCounter; // 0x30
	private bool isCombo; // 0x34
	private PlayerAnim anim; // 0x38
	private EnemyAI.AttackTrigger currentComboState; // 0x40
	private TagManager tagManager; // 0x48
	public Rigidbody2D theRB; // 0x50
	private GameObject attackPoint; // 0x58
	public GameObject enemy; // 0x60
	private SkillManager skillManager; // 0x68
	private CombatFunc combatFunc; // 0x70
	[Header("Ki")]
	public HealthManager healthManager; // 0x78
	private float moveSpeed; // 0x80
	public float turnSpeed; // 0x84
	[HideInInspector]
	public float angle; // 0x88
	[HideInInspector]
	[Header("After-Image")]
	public float afterImageCounter; // 0x8C
	[Header("Forward_Attack")]
	[HideInInspector]
	public float forwardAtkCounter; // 0x90
	[HideInInspector]
	[Header("KnockBack")]
	public bool knockBack; // 0x94
	[HideInInspector]
	public float knockBackCounter; // 0x98
	[Header("Hurt")]
	private bool hurt; // 0x9C
	[Header("Hurt")]
	private bool stun; // 0x9D
	private float hurtCounter; // 0xA0
	private bool bounced; // 0xA4
	[Header("AI")]
	private float stateCounter; // 0xA8
	public float standTime; // 0xAC
	public float powerUpTime; // 0xB0
	public float moveTime; // 0xB4
	public float jumpTime; // 0xB8
	public float countDownTime; // 0xBC
	public float skill3Time; // 0xC0
	public float punchTime; // 0xC4
	private int stateNum; // 0xC8
	private float distanceToPlayer; // 0xCC
	private float dashTime; // 0xD0
	private float dashCounter; // 0xD4
	private float countDownCounter; // 0xD8
	private float skill3Counter; // 0xDC
	private bool powerUp; // 0xE0
	private PlayerAnim enemyAnim; // 0xE8

	// Methods

	// RVA: 0x9FF63C Offset: 0x9FF63C VA: 0x9FF63C
	public void SetAnim(PlayerAnim newAnim) { }

	// RVA: 0x9FF644 Offset: 0x9FF644 VA: 0x9FF644
	private void Start() { }

	// RVA: 0x9FFC64 Offset: 0x9FFC64 VA: 0x9FFC64
	public void SetAttackCounter() { }

	// RVA: 0x9FFD68 Offset: 0x9FFD68 VA: 0x9FFD68
	public void SetEnemy(GameObject newEnemy) { }

	// RVA: 0x9FFD70 Offset: 0x9FFD70 VA: 0x9FFD70
	public void SetEnemyAnim(PlayerAnim newEnemyAnim) { }

	// RVA: 0x9FFD78 Offset: 0x9FFD78 VA: 0x9FFD78
	public void MoveFWEnemy() { }

	// RVA: 0x9FFF1C Offset: 0x9FFF1C VA: 0x9FFF1C
	public void Dodge() { }

	// RVA: 0x9FFF90 Offset: 0x9FFF90 VA: 0x9FFF90
	private void NearDis() { }

	// RVA: 0xA0058C Offset: 0xA0058C VA: 0xA0058C
	private void MiddleDis() { }

	// RVA: 0xA00D18 Offset: 0xA00D18 VA: 0xA00D18
	private void FarDis() { }

	// RVA: 0xA011FC Offset: 0xA011FC VA: 0xA011FC
	private void NearDisM() { }

	// RVA: 0xA0159C Offset: 0xA0159C VA: 0xA0159C
	private void MiddleDisM() { }

	// RVA: 0xA01C00 Offset: 0xA01C00 VA: 0xA01C00
	private void FarDisM() { }

	// RVA: 0xA02108 Offset: 0xA02108 VA: 0xA02108
	private void NearDisEz() { }

	// RVA: 0xA02480 Offset: 0xA02480 VA: 0xA02480
	private void MiddleDisEz() { }

	// RVA: 0xA029BC Offset: 0xA029BC VA: 0xA029BC
	private void FarDisEz() { }

	// RVA: 0xA00C28 Offset: 0xA00C28 VA: 0xA00C28
	private void Jump() { }

	// RVA: 0x9FFE34 Offset: 0x9FFE34 VA: 0x9FFE34
	private void Dash() { }

	// RVA: 0x9FFDFC Offset: 0x9FFDFC VA: 0x9FFDFC
	private void SuperTele() { }

	// RVA: 0xA02EAC Offset: 0xA02EAC VA: 0xA02EAC
	private void Skill3() { }

	// RVA: 0xA00C14 Offset: 0xA00C14 VA: 0xA00C14
	private void PowerUp() { }

	// RVA: 0x9FF994 Offset: 0x9FF994 VA: 0x9FF994
	private void StartSet() { }

	// RVA: 0xA02EE4 Offset: 0xA02EE4 VA: 0xA02EE4
	public void ChangeMoveSpeedByRate(float rate) { }

	// RVA: 0xA02EF4 Offset: 0xA02EF4 VA: 0xA02EF4
	public void SetMoveSpeed(float targetSpeed) { }

	// RVA: 0xA02EFC Offset: 0xA02EFC VA: 0xA02EFC
	public float GetMoveSpeed() { }

	// RVA: 0xA02F04 Offset: 0xA02F04 VA: 0xA02F04
	public GameObject GetAttackPoint() { }

	// RVA: 0xA02F0C Offset: 0xA02F0C VA: 0xA02F0C
	private void Update() { }

	// RVA: 0x9FCCEC Offset: 0x9FCCEC VA: 0x9FCCEC
	public void AddComboCounter() { }

	// RVA: 0x9FFE6C Offset: 0x9FFE6C VA: 0x9FFE6C
	private void Move() { }

	// RVA: 0xA032CC Offset: 0xA032CC VA: 0xA032CC
	private void MoveReverseEnemy() { }

	// RVA: 0xA033D8 Offset: 0xA033D8 VA: 0xA033D8
	private void FixedUpdate() { }

	// RVA: 0xA046C4 Offset: 0xA046C4 VA: 0xA046C4
	public void Rota() { }

	// RVA: 0xA048B8 Offset: 0xA048B8 VA: 0xA048B8
	public void SetKnockBack() { }

	// RVA: 0xA04A70 Offset: 0xA04A70 VA: 0xA04A70
	public void SetHurt(bool isPunch) { }

	// RVA: 0xA04B0C Offset: 0xA04B0C VA: 0xA04B0C
	public void SetHurtStun(bool isPunch) { }

	// RVA: 0xA03184 Offset: 0xA03184 VA: 0xA03184
	private void Flip() { }

	// RVA: 0xA0457C Offset: 0xA0457C VA: 0xA0457C
	private void FlipReverse() { }

	// RVA: 0x9FFACC Offset: 0x9FFACC VA: 0x9FFACC
	public void FlipToEnemy() { }

	// RVA: 0xA04BB0 Offset: 0xA04BB0 VA: 0xA04BB0
	public void FlipOpoToEnemy() { }

	[IteratorStateMachine(typeof(EnemyAI.<SetMoveSpeedForATime>d__86))]
	// RVA: 0xA04D48 Offset: 0xA04D48 VA: 0xA04D48
	private IEnumerator SetMoveSpeedForATime(float time, Vector2 speedVec) { }

	// RVA: 0xA0314C Offset: 0xA0314C VA: 0xA0314C
	public void ResetCombo() { }

	// RVA: 0xA03160 Offset: 0xA03160 VA: 0xA03160
	public void SetKnockDownTag() { }

	// RVA: 0xA04E08 Offset: 0xA04E08 VA: 0xA04E08
	public void SetKnockDownTagOff() { }

	// RVA: 0xA04E2C Offset: 0xA04E2C VA: 0xA04E2C
	public float FollowEnemyRotZ(Transform attackpoint) { }

	// RVA: 0xA04A08 Offset: 0xA04A08 VA: 0xA04A08
	public float FollowEnemyRotZByVector3(Vector3 attackpoint) { }

	// RVA: 0xA04EA0 Offset: 0xA04EA0 VA: 0xA04EA0
	public float PlayerRotZ() { }

	// RVA: 0xA04EEC Offset: 0xA04EEC VA: 0xA04EEC
	public void Ki_PowerUp() { }

	// RVA: 0x9FCD6C Offset: 0x9FCD6C VA: 0x9FCD6C
	public void Ki_Attack() { }

	// RVA: 0xA00338 Offset: 0xA00338 VA: 0xA00338
	private void Attack() { }

	// RVA: 0xA04560 Offset: 0xA04560 VA: 0xA04560
	public void SetSpeedZero() { }

	// RVA: 0xA04F20 Offset: 0xA04F20 VA: 0xA04F20
	public void .ctor() { }
}

// Namespace: 
public class Explosion : MonoBehaviour // TypeDefIndex: 7985
{
	// Fields
	private string enemyTag; // 0x18

	// Methods

	// RVA: 0xA05090 Offset: 0xA05090 VA: 0xA05090
	private void Start() { }

	// RVA: 0xA05194 Offset: 0xA05194 VA: 0xA05194
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA0522C Offset: 0xA0522C VA: 0xA0522C
	public void .ctor() { }
}

// Namespace: 
public class FadeScreen : MonoBehaviour // TypeDefIndex: 7986
{
	// Fields
	public static FadeScreen instance; // 0x0
	public Animator animator; // 0x18

	// Methods

	// RVA: 0xA05234 Offset: 0xA05234 VA: 0xA05234
	private void Awake() { }

	// RVA: 0xA0528C Offset: 0xA0528C VA: 0xA0528C
	public void Close() { }

	// RVA: 0xA05310 Offset: 0xA05310 VA: 0xA05310
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class FallBall.<DestroyThis>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7987
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FallBall <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA06CA4 Offset: 0xA06CA4 VA: 0xA06CA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA06CDC Offset: 0xA06CDC VA: 0xA06CDC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA06CE0 Offset: 0xA06CE0 VA: 0xA06CE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA06F5C Offset: 0xA06F5C VA: 0xA06F5C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA06F64 Offset: 0xA06F64 VA: 0xA06F64 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA06FA4 Offset: 0xA06FA4 VA: 0xA06FA4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class FallBall : MonoBehaviour // TypeDefIndex: 7988
{
	// Fields
	public float moveSpeed; // 0x18
	public float waitToDestroy; // 0x1C
	public float accomTime; // 0x20
	public float slowSpeed; // 0x24
	private float accomCounter; // 0x28
	public GameObject hitFx; // 0x30
	public GameObject explodeFx; // 0x38
	public GameObject fireFx; // 0x40
	private Rigidbody2D theRB; // 0x48
	private GameObject enemy; // 0x50
	private Animator anim; // 0x58
	private bool startedDestroy; // 0x60
	public bool isBigger; // 0x61
	public bool isBall; // 0x62
	public float biggerScale; // 0x64
	private Vector3 biggerVec; // 0x68
	private bool reached; // 0x74
	public float startVel; // 0x78
	public bool hasSprite; // 0x7C
	public GameObject sprite; // 0x80
	private bool hasAnim; // 0x88
	public bool stopAnimWhenCol; // 0x89
	public bool isVamp; // 0x8A
	private DamageInfo damageInfo; // 0x90
	public float vampRate; // 0x98
	public bool isFall; // 0x9C
	public bool isCurve; // 0x9D
	private float a; // 0xA0
	private float b; // 0xA4

	// Methods

	// RVA: 0xA05318 Offset: 0xA05318 VA: 0xA05318
	private void Start() { }

	// RVA: 0xA059DC Offset: 0xA059DC VA: 0xA059DC
	private void Update() { }

	// RVA: 0xA05A10 Offset: 0xA05A10 VA: 0xA05A10
	private void FixedUpdate() { }

	// RVA: 0xA06520 Offset: 0xA06520 VA: 0xA06520
	public float FollowEnemyRotZ() { }

	// RVA: 0xA065A4 Offset: 0xA065A4 VA: 0xA065A4
	private void OnTriggerEnter2D(Collider2D collision) { }

	[IteratorStateMachine(typeof(FallBall.<DestroyThis>d__34))]
	// RVA: 0xA06A38 Offset: 0xA06A38 VA: 0xA06A38
	private IEnumerator DestroyThis() { }

	// RVA: 0xA06AAC Offset: 0xA06AAC VA: 0xA06AAC
	public void DestroyThisNow() { }

	// RVA: 0xA06218 Offset: 0xA06218 VA: 0xA06218
	public void DestroyWhenOut() { }

	// RVA: 0xA06CCC Offset: 0xA06CCC VA: 0xA06CCC
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class Fireball.<DestroyThis>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 7989
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Fireball <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA0938C Offset: 0xA0938C VA: 0xA0938C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA093B4 Offset: 0xA093B4 VA: 0xA093B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA093B8 Offset: 0xA093B8 VA: 0xA093B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA096CC Offset: 0xA096CC VA: 0xA096CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA096D4 Offset: 0xA096D4 VA: 0xA096D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA09714 Offset: 0xA09714 VA: 0xA09714 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class Fireball : MonoBehaviour // TypeDefIndex: 7990
{
	// Fields
	private SpriteRenderer theSR; // 0x18
	public float moveSpeed; // 0x20
	public float waitToDestroy; // 0x24
	public float accomTime; // 0x28
	public float slowSpeed; // 0x2C
	private float accomCounter; // 0x30
	private float _animationTimePosition; // 0x34
	private float startYPos; // 0x38
	public bool rotFollowEnemy; // 0x3C
	public bool rotStartMove; // 0x3D
	private bool rotStarted; // 0x3E
	public GameObject hitFx; // 0x40
	public GameObject explodeFx; // 0x48
	public GameObject fireFx; // 0x50
	private Rigidbody2D theRB; // 0x58
	public bool isMultiDmg; // 0x60
	public bool desAfterAccom; // 0x61
	public bool isCurve; // 0x62
	private int ranIndex; // 0x64
	private Vector2 curveVec; // 0x68
	private float xDis; // 0x70
	private float moveTime; // 0x74
	private GameObject enemy; // 0x78
	private Animator anim; // 0x80
	private bool rotated; // 0x88
	private bool startedDestroy; // 0x89
	private bool fireFxInstantiated; // 0x8A
	public bool isBigger; // 0x8B
	public bool isBall; // 0x8C
	public bool startWhenCall; // 0x8D
	public bool onlyHorizon; // 0x8E
	public float biggerScale; // 0x90
	private Vector3 biggerVec; // 0x94
	private float ePosX; // 0xA0
	private float eFirstPosX; // 0xA4
	private Collider2D col; // 0xA8
	public float periodTime; // 0xB0
	private float periodCounter; // 0xB4
	public bool isRot; // 0xB8
	public bool notRotAccom; // 0xB9
	public float rotSpeed; // 0xBC
	public bool hasSprite; // 0xC0
	public GameObject sprite; // 0xC8
	private bool hasAnim; // 0xD0
	public bool stopAnimWhenCol; // 0xD1
	public bool stayStill; // 0xD2
	public bool isVamp; // 0xD3
	private DamageInfo damageInfo; // 0xD8
	public float vampRate; // 0xE0
	public Vector2 lastPos; // 0xE4
	private bool touched; // 0xEC
	public bool isGroundSkill; // 0xED
	public bool notChangeSpeed; // 0xEE
	public bool checkParent; // 0xEF
	public PlayerAnim parentAnim; // 0xF0
	public bool isStayAWhile; // 0xF8
	public bool nearlyAccurately; // 0xF9
	public bool damageByFx; // 0xFA
	public Vector2 accuRange; // 0xFC
	private Vector2 target; // 0x104
	private Vector3 randomAccurately; // 0x10C

	// Methods

	// RVA: 0xA06FAC Offset: 0xA06FAC VA: 0xA06FAC
	private void Start() { }

	// RVA: 0xA075A0 Offset: 0xA075A0 VA: 0xA075A0
	private void Update() { }

	// RVA: 0xA07798 Offset: 0xA07798 VA: 0xA07798
	public void SetBiggerWhenCall() { }

	// RVA: 0xA077A0 Offset: 0xA077A0 VA: 0xA077A0
	private void FixedUpdate() { }

	// RVA: 0xA086BC Offset: 0xA086BC VA: 0xA086BC
	public float FollowEnemyRotZ() { }

	// RVA: 0xA0862C Offset: 0xA0862C VA: 0xA0862C
	public float NearlyFollowEnemyRotZ() { }

	// RVA: 0xA08CA0 Offset: 0xA08CA0 VA: 0xA08CA0
	private void OnTriggerEnter2D(Collider2D collision) { }

	[IteratorStateMachine(typeof(Fireball.<DestroyThis>d__68))]
	// RVA: 0xA08740 Offset: 0xA08740 VA: 0xA08740
	private IEnumerator DestroyThis() { }

	// RVA: 0xA087B4 Offset: 0xA087B4 VA: 0xA087B4
	public void DestroyThisNow() { }

	// RVA: 0xA08A3C Offset: 0xA08A3C VA: 0xA08A3C
	public void DestroyWhenOut() { }

	// RVA: 0xA0931C Offset: 0xA0931C VA: 0xA0931C
	public void .ctor() { }
}

// Namespace: 
public class FloatAnim : MonoBehaviour // TypeDefIndex: 7991
{
	// Fields
	public bool isVer; // 0x18
	public float startPos; // 0x1C
	public float targetPos; // 0x20
	public float floatTime; // 0x24
	private float dis; // 0x28
	private bool isFinished; // 0x2C
	public RectTransform rectTransform; // 0x30

	// Methods

	// RVA: 0xA0971C Offset: 0xA0971C VA: 0xA0971C
	private void Start() { }

	// RVA: 0xA097B8 Offset: 0xA097B8 VA: 0xA097B8
	private void FixedUpdate() { }

	// RVA: 0xA0996C Offset: 0xA0996C VA: 0xA0996C
	public void .ctor() { }
}

// Namespace: 
public class FreezeBody : StateMachineBehaviour // TypeDefIndex: 7992
{
	// Fields
	private Rigidbody2D rb; // 0x18
	public bool disCol; // 0x20

	// Methods

	// RVA: 0xA09974 Offset: 0xA09974 VA: 0xA09974 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA09A40 Offset: 0xA09A40 VA: 0xA09A40 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA09A60 Offset: 0xA09A60 VA: 0xA09A60
	public void .ctor() { }
}

// Namespace: 
public class FWA : MonoBehaviour // TypeDefIndex: 7993
{
	// Fields
	private GameObject enemy; // 0x18
	private Collider2D col; // 0x20
	public GameObject hitFx; // 0x28
	public GameObject boomFx; // 0x30
	private bool isFWA; // 0x38
	private bool isPlayer; // 0x39
	[HideInInspector]
	public bool attacked; // 0x3A
	public bool isBoom; // 0x3B
	public bool isShield; // 0x3C
	public bool canRecorKi; // 0x3D
	public bool canRecorHP; // 0x3E
	private HealthManager healthManager; // 0x40
	private SkillManager eSKMG; // 0x48

	// Methods

	// RVA: 0xA09A68 Offset: 0xA09A68 VA: 0xA09A68
	private void Start() { }

	// RVA: 0xA09C0C Offset: 0xA09C0C VA: 0xA09C0C
	private void Update() { }

	// RVA: 0xA09EE0 Offset: 0xA09EE0 VA: 0xA09EE0
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA0A700 Offset: 0xA0A700 VA: 0xA0A700
	public void ShieldOff() { }

	// RVA: 0xA0A770 Offset: 0xA0A770 VA: 0xA0A770
	public void ShieldOn() { }

	// RVA: 0xA0A7E0 Offset: 0xA0A7E0 VA: 0xA0A7E0
	public void .ctor() { }
}

// Namespace: 
public class FWShot : StateMachineBehaviour // TypeDefIndex: 7994
{
	// Fields
	public bool isFreezeBody; // 0x18
	private Rigidbody2D rb; // 0x20

	// Methods

	// RVA: 0xA0A7E8 Offset: 0xA0A7E8 VA: 0xA0A7E8 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA0A8C0 Offset: 0xA0A8C0 VA: 0xA0A8C0 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA0A9A0 Offset: 0xA0A9A0 VA: 0xA0A9A0
	public void .ctor() { }
}

// Namespace: 
public class GetData : MonoBehaviour // TypeDefIndex: 7995
{
	// Fields
	private int coins; // 0x18
	private int keys; // 0x1C
	public Dictionary<string, bool> keyValuePairs; // 0x20
	public Dictionary<string, bool> unlocked; // 0x28
	public Dictionary<string, bool> notUnlockYet; // 0x30
	private bool claimed; // 0x38
	public string lastDay; // 0x40
	public bool startedBF; // 0x48
	public int sCounter; // 0x4C
	public int[] fighters1; // 0x50
	public int[] fighters2; // 0x58
	public int[] fighters3; // 0x60
	public int winner; // 0x68
	public static GetData instance; // 0x0

	// Methods

	// RVA: 0xA0A9A8 Offset: 0xA0A9A8 VA: 0xA0A9A8
	private void Awake() { }

	// RVA: 0xA0AB74 Offset: 0xA0AB74 VA: 0xA0AB74
	private void SaveData() { }

	// RVA: 0xA0B040 Offset: 0xA0B040 VA: 0xA0B040
	private void SaveWithoutList() { }

	// RVA: 0xA0AC20 Offset: 0xA0AC20 VA: 0xA0AC20
	public void SaveList() { }

	// RVA: 0xA0AAA4 Offset: 0xA0AAA4 VA: 0xA0AAA4
	public void LoadData() { }

	// RVA: 0xA0B290 Offset: 0xA0B290 VA: 0xA0B290
	public void AddCoins(int coinAmount) { }

	// RVA: 0xA0B2A0 Offset: 0xA0B2A0 VA: 0xA0B2A0
	public void WithDrawCoins(int coinAmount) { }

	// RVA: 0xA0B3EC Offset: 0xA0B3EC VA: 0xA0B3EC
	public void AddKeys(int keyAmount) { }

	// RVA: 0xA0B3FC Offset: 0xA0B3FC VA: 0xA0B3FC
	public void WithDrawKeys(int keyAmount) { }

	// RVA: 0xA0B470 Offset: 0xA0B470 VA: 0xA0B470
	public int GetCoins() { }

	// RVA: 0xA0B478 Offset: 0xA0B478 VA: 0xA0B478
	public int GetKeys() { }

	// RVA: 0xA0B480 Offset: 0xA0B480 VA: 0xA0B480
	public void AddChar(string charName) { }

	// RVA: 0xA0B540 Offset: 0xA0B540 VA: 0xA0B540
	public void DeleteChar(string charName) { }

	// RVA: 0xA0B5DC Offset: 0xA0B5DC VA: 0xA0B5DC
	public void DeleteAllKey() { }

	// RVA: 0xA0B790 Offset: 0xA0B790 VA: 0xA0B790
	public void Claim() { }

	// RVA: 0xA0B800 Offset: 0xA0B800 VA: 0xA0B800
	public void ResetClaim() { }

	// RVA: 0xA0B808 Offset: 0xA0B808 VA: 0xA0B808
	public bool CurrentClaim() { }

	// RVA: 0xA0B810 Offset: 0xA0B810 VA: 0xA0B810
	public void Gatcha() { }

	// RVA: 0xA0BA4C Offset: 0xA0BA4C VA: 0xA0BA4C
	public void SetSCounter(int set, int[] fighterS1) { }

	// RVA: 0xA0BA7C Offset: 0xA0BA7C VA: 0xA0BA7C
	public void SetTableS2(bool uWin) { }

	// RVA: 0xA0BC18 Offset: 0xA0BC18 VA: 0xA0BC18
	public void SetRandomS3() { }

	// RVA: 0xA0BCF4 Offset: 0xA0BCF4 VA: 0xA0BCF4
	public void SetRandomWinner() { }

	// RVA: 0xA0BD50 Offset: 0xA0BD50 VA: 0xA0BD50
	public void SetTableS3(bool uWin) { }

	// RVA: 0xA0BEC0 Offset: 0xA0BEC0 VA: 0xA0BEC0
	public void SetWinner(bool uWin) { }

	// RVA: 0xA0BF18 Offset: 0xA0BF18 VA: 0xA0BF18
	public void .ctor() { }
}

// Namespace: 
public class Giftcode : MonoBehaviour // TypeDefIndex: 7996
{
	// Fields
	public TMP_InputField inputField; // 0x18
	public GameObject inforTable; // 0x20
	public GameObject table; // 0x28
	public GameObject alreadyText; // 0x30
	public GameObject errorText; // 0x38
	public GameObject claimBtn; // 0x40
	public GameObject charObj; // 0x48
	public TextMeshProUGUI coinText; // 0x50
	public Image charAvt; // 0x58
	public Sprite avtTarget; // 0x60

	// Methods

	// RVA: 0xA0C044 Offset: 0xA0C044 VA: 0xA0C044
	public void SetGiftCoin(int coin) { }

	// RVA: 0xA0C1EC Offset: 0xA0C1EC VA: 0xA0C1EC
	public void Submit() { }

	// RVA: 0xA0C6AC Offset: 0xA0C6AC VA: 0xA0C6AC
	public void RandomUnhaveChar() { }

	// RVA: 0xA0C9F4 Offset: 0xA0C9F4 VA: 0xA0C9F4
	public void Out() { }

	// RVA: 0xA0CA64 Offset: 0xA0CA64 VA: 0xA0CA64
	public void In() { }

	// RVA: 0xA0CAD4 Offset: 0xA0CAD4 VA: 0xA0CAD4
	public void .ctor() { }
}

// Namespace: 
public class GLController : MonoBehaviour // TypeDefIndex: 7997
{
	// Fields
	public float darkLight; // 0x18
	public float darkTime; // 0x1C
	private float counter; // 0x20
	private Light2D glLight; // 0x28
	public static GLController instance; // 0x0

	// Methods

	// RVA: 0xA0CADC Offset: 0xA0CADC VA: 0xA0CADC
	private void Awake() { }

	// RVA: 0xA0CB6C Offset: 0xA0CB6C VA: 0xA0CB6C
	private void FixedUpdate() { }

	// RVA: 0xA0CC4C Offset: 0xA0CC4C VA: 0xA0CC4C
	public void SetDark() { }

	// RVA: 0xA0CC74 Offset: 0xA0CC74 VA: 0xA0CC74
	public void .ctor() { }
}

// Namespace: 
public class HealthManager : MonoBehaviour // TypeDefIndex: 7998
{
	// Fields
	public bool isPlayer; // 0x18
	private PlayerMovement playerMovement; // 0x20
	private EnemyAI enemyAI; // 0x28
	private PlayerAnim anim; // 0x30
	[SerializeField]
	private Rigidbody2D theRB; // 0x38
	[Header("Health")]
	public float HPScale; // 0x40
	[SerializeField]
	private int currentHP; // 0x44
	[SerializeField]
	private int maxHP; // 0x48
	[Header("Ki")]
	[SerializeField]
	private int currentKi; // 0x4C
	[Header("Ki")]
	[SerializeField]
	private int maxKi; // 0x50
	[Header("Ki")]
	[SerializeField]
	private int currentTKi; // 0x54
	[HideInInspector]
	public bool isTransform; // 0x58
	private float transformKi; // 0x5C
	private float transformKiMax; // 0x60
	private float transformKiSpeed; // 0x64
	public bool canTransform; // 0x68
	private SkillManager skillManager; // 0x70

	// Methods

	// RVA: 0xA0CC7C Offset: 0xA0CC7C VA: 0xA0CC7C
	public float GetCurrentTransformKi() { }

	// RVA: 0xA0CC84 Offset: 0xA0CC84 VA: 0xA0CC84
	public float GetMaxTransformKi() { }

	// RVA: 0xA0CC8C Offset: 0xA0CC8C VA: 0xA0CC8C
	public void ResetTransformKi() { }

	// RVA: 0xA0CC94 Offset: 0xA0CC94 VA: 0xA0CC94
	public void StartFunc() { }

	// RVA: 0xA0CE5C Offset: 0xA0CE5C VA: 0xA0CE5C
	public void TransformSet(int newHP, int newKi, int newTKi) { }

	// RVA: 0xA0CE9C Offset: 0xA0CE9C VA: 0xA0CE9C
	private void Start() { }

	// RVA: 0xA0CF0C Offset: 0xA0CF0C VA: 0xA0CF0C
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA0D784 Offset: 0xA0D784 VA: 0xA0D784
	public void TakeDamage(int dmgAmount) { }

	// RVA: 0xA0DDB0 Offset: 0xA0DDB0 VA: 0xA0DDB0
	public void ConsumKi(int kiAmount) { }

	// RVA: 0xA0DDE4 Offset: 0xA0DDE4 VA: 0xA0DDE4
	public void ConsumKiNTKi(int kiAmount, float rate) { }

	// RVA: 0xA0DE38 Offset: 0xA0DE38 VA: 0xA0DE38
	public int GetCurrentHealth() { }

	// RVA: 0xA0DE40 Offset: 0xA0DE40 VA: 0xA0DE40
	public int GetMaxHealth() { }

	// RVA: 0xA0DE48 Offset: 0xA0DE48 VA: 0xA0DE48
	public int GetCurrentKi() { }

	// RVA: 0xA0DE50 Offset: 0xA0DE50 VA: 0xA0DE50
	public int GetCurrentTKi() { }

	// RVA: 0xA0DE58 Offset: 0xA0DE58 VA: 0xA0DE58
	public int GetMaxKi() { }

	// RVA: 0xA0DE60 Offset: 0xA0DE60 VA: 0xA0DE60
	public void RecorKi_Attack(int kiAmount) { }

	// RVA: 0xA0A6D0 Offset: 0xA0A6D0 VA: 0xA0A6D0
	public void RecorKi(int kiAmount) { }

	// RVA: 0xA0DE90 Offset: 0xA0DE90 VA: 0xA0DE90
	public void RecorHp(int hpAmount) { }

	// RVA: 0xA0DEA8 Offset: 0xA0DEA8 VA: 0xA0DEA8
	public void RecorKi_PU(int kiAmount) { }

	// RVA: 0xA0DEE8 Offset: 0xA0DEE8 VA: 0xA0DEE8
	public void SetAnim(PlayerAnim newAnim) { }

	// RVA: 0xA0DEF0 Offset: 0xA0DEF0 VA: 0xA0DEF0
	private void Update() { }

	// RVA: 0xA0E00C Offset: 0xA0E00C VA: 0xA0E00C
	public void .ctor() { }
}

// Namespace: 
public class IAPManager : MonoBehaviour // TypeDefIndex: 7999
{
	// Fields
	[SerializeField]
	private string coin_5k; // 0x18
	[SerializeField]
	private string coin_19k; // 0x20
	[SerializeField]
	private string coin_36k; // 0x28
	[SerializeField]
	private string coin_81k; // 0x30
	[SerializeField]
	private string coin_490k; // 0x38
	public GameObject successTable; // 0x40
	public GameObject failTable; // 0x48
	public TextMeshProUGUI coinText; // 0x50

	// Methods

	// RVA: 0xA0E034 Offset: 0xA0E034 VA: 0xA0E034
	public void OnPurchaseComplete(Product product) { }

	// RVA: 0xA0E38C Offset: 0xA0E38C VA: 0xA0E38C
	public void OnPurchaseFailure(Product product, PurchaseFailureReason failReason) { }

	// RVA: 0xA0E488 Offset: 0xA0E488 VA: 0xA0E488
	public void .ctor() { }
}

// Namespace: 
public class InforPriceTable : MonoBehaviour // TypeDefIndex: 8000
{
	// Fields
	public static InforPriceTable instance; // 0x0
	private SelectMenu selectMenu; // 0x18
	private UIElement uIElement; // 0x20
	public GameObject buyTable; // 0x28
	public Image buyAVt; // 0x30
	public TextMeshProUGUI buyPriceLabel; // 0x38
	public GameObject warnText; // 0x40
	public Image idleSprite; // 0x48
	public GameObject inforTable; // 0x50
	public Slider hpSlider; // 0x58
	public Slider kiSlider; // 0x60
	public Slider effectSlider; // 0x68
	public Slider damageSlider; // 0x70

	// Methods

	// RVA: 0xA0E520 Offset: 0xA0E520 VA: 0xA0E520
	private void Start() { }

	// RVA: 0xA0E578 Offset: 0xA0E578 VA: 0xA0E578
	public void BuyTable() { }

	// RVA: 0xA0E66C Offset: 0xA0E66C VA: 0xA0E66C
	public void UnlockClick() { }

	// RVA: 0xA0E774 Offset: 0xA0E774 VA: 0xA0E774
	public void SetSelectMenu(SelectMenu selectmenu) { }

	// RVA: 0xA0E7B4 Offset: 0xA0E7B4 VA: 0xA0E7B4
	public void InforTable() { }

	// RVA: 0xA0E954 Offset: 0xA0E954 VA: 0xA0E954
	public void .ctor() { }
}

// Namespace: 
public class InterstitialAd : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener // TypeDefIndex: 8001
{
	// Fields
	[SerializeField]
	private string _androidAdUnitId; // 0x18
	[SerializeField]
	private string _iOsAdUnitId; // 0x20
	private string _adUnitId; // 0x28
	public static InterstitialAd instance; // 0x0

	// Methods

	// RVA: 0xA0E95C Offset: 0xA0E95C VA: 0xA0E95C
	private void Start() { }

	// RVA: 0xA0EA64 Offset: 0xA0EA64 VA: 0xA0EA64
	public void LoadAd() { }

	// RVA: 0xA0EB00 Offset: 0xA0EB00 VA: 0xA0EB00
	public void ShowAd() { }

	// RVA: 0xA0EB74 Offset: 0xA0EB74 VA: 0xA0EB74 Slot: 4
	public void OnUnityAdsAdLoaded(string adUnitId) { }

	// RVA: 0xA0EB78 Offset: 0xA0EB78 VA: 0xA0EB78 Slot: 5
	public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message) { }

	// RVA: 0xA0EB84 Offset: 0xA0EB84 VA: 0xA0EB84 Slot: 6
	public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message) { }

	// RVA: 0xA0EB90 Offset: 0xA0EB90 VA: 0xA0EB90 Slot: 7
	public void OnUnityAdsShowStart(string adUnitId) { }

	// RVA: 0xA0EB94 Offset: 0xA0EB94 VA: 0xA0EB94 Slot: 8
	public void OnUnityAdsShowClick(string adUnitId) { }

	// RVA: 0xA0EB98 Offset: 0xA0EB98 VA: 0xA0EB98 Slot: 9
	public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState) { }

	// RVA: 0xA0EBEC Offset: 0xA0EBEC VA: 0xA0EBEC
	public void .ctor() { }
}

// Namespace: 
public class Jump : StateMachineBehaviour // TypeDefIndex: 8002
{
	// Methods

	// RVA: 0xA0EC70 Offset: 0xA0EC70 VA: 0xA0EC70 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA0ED2C Offset: 0xA0ED2C VA: 0xA0ED2C
	public void .ctor() { }
}

// Namespace: 
public class JumpingOff : StateMachineBehaviour // TypeDefIndex: 8003
{
	// Fields
	private PlayerAnim anim; // 0x18

	// Methods

	// RVA: 0xA0ED34 Offset: 0xA0ED34 VA: 0xA0ED34 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA0EE54 Offset: 0xA0EE54 VA: 0xA0EE54 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA0EE70 Offset: 0xA0EE70 VA: 0xA0EE70
	public void .ctor() { }
}

// Namespace: 
public class JustLoadScene : MonoBehaviour // TypeDefIndex: 8004
{
	// Methods

	// RVA: 0xA0EE78 Offset: 0xA0EE78 VA: 0xA0EE78
	private void Start() { }

	// RVA: 0xA0EEE0 Offset: 0xA0EEE0 VA: 0xA0EEE0
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class Kamehameha.<DestroyThisCo>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8005
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Kamehameha <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA0FA44 Offset: 0xA0FA44 VA: 0xA0FA44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA0FAEC Offset: 0xA0FAEC VA: 0xA0FAEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA0FAF0 Offset: 0xA0FAF0 VA: 0xA0FAF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA0FBE4 Offset: 0xA0FBE4 VA: 0xA0FBE4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA0FBEC Offset: 0xA0FBEC VA: 0xA0FBEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA0FC2C Offset: 0xA0FC2C VA: 0xA0FC2C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class Kamehameha : MonoBehaviour // TypeDefIndex: 8006
{
	// Fields
	public float moveSpeed; // 0x18
	public float hMoveSpeed; // 0x1C
	public bool isBigger; // 0x20
	private float startSpeed; // 0x24
	public SpriteRenderer theSR; // 0x28
	public CapsuleCollider2D capsuleCollider; // 0x30
	private Vector2 v1; // 0x38
	private Vector2 v2; // 0x40
	private Vector2 v3; // 0x48
	public float waitToDestroy; // 0x50
	public float waitToDestroyExplodeFx; // 0x54
	public float slowSpeed; // 0x58
	public bool rotFollowEnemy; // 0x5C
	public GameObject hitFx; // 0x60
	public GameObject explodeFx; // 0x68
	public bool explosionIsPtc; // 0x70
	public bool isMultiDmg; // 0x71
	public GameObject enemy; // 0x78
	private bool startedDestroy; // 0x80
	private Animator anim; // 0x88
	public float biggerScale; // 0x90
	public PlayerAnim parentAnim; // 0x98
	public SkillContainer containerAnim; // 0xA0
	private Collider2D col; // 0xA8
	public float periodTime; // 0xB0
	private float periodCounter; // 0xB4
	public bool isRot; // 0xB8
	public float rotSpeed; // 0xBC
	public bool hasSprite; // 0xC0
	public GameObject sprite; // 0xC8
	public float destroySpeed; // 0xD0
	public TagManager tagManager; // 0xD8
	public bool hasScaleHz; // 0xE0
	public ScaleHz scaleHz; // 0xE8
	[SerializeField]
	private float maxTime; // 0xF0
	private float timeCounter; // 0xF4
	private bool isEnd; // 0xF8
	public bool isSecondKame; // 0xF9

	// Methods

	// RVA: 0xA0EEE8 Offset: 0xA0EEE8 VA: 0xA0EEE8
	private void Start() { }

	// RVA: 0xA0F18C Offset: 0xA0F18C VA: 0xA0F18C
	private void Update() { }

	// RVA: 0xA0F734 Offset: 0xA0F734 VA: 0xA0F734
	private void OnTriggerExit2D(Collider2D collision) { }

	// RVA: 0xA0F740 Offset: 0xA0F740 VA: 0xA0F740
	private void OnTriggerEnter2D(Collider2D collision) { }

	[IteratorStateMachine(typeof(Kamehameha.<DestroyThisCo>d__42))]
	// RVA: 0xA0F9D0 Offset: 0xA0F9D0 VA: 0xA0F9D0
	private IEnumerator DestroyThisCo() { }

	// RVA: 0xA0F514 Offset: 0xA0F514 VA: 0xA0F514
	public void DestroyThis() { }

	// RVA: 0xA0F494 Offset: 0xA0F494 VA: 0xA0F494
	public void StartDestroyNow() { }

	// RVA: 0xA0FAD4 Offset: 0xA0FAD4 VA: 0xA0FAD4
	public void .ctor() { }
}

// Namespace: 
public class KnockDownPoint : MonoBehaviour // TypeDefIndex: 8007
{
	// Fields
	public Collider2D col; // 0x18

	// Methods

	// RVA: 0xA0FC34 Offset: 0xA0FC34 VA: 0xA0FC34
	private void Start() { }

	// RVA: 0xA0FCDC Offset: 0xA0FCDC VA: 0xA0FCDC
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA0FE24 Offset: 0xA0FE24 VA: 0xA0FE24
	public void .ctor() { }
}

// Namespace: 
public class KnockDownScript : StateMachineBehaviour // TypeDefIndex: 8008
{
	// Methods

	// RVA: 0xA0FE2C Offset: 0xA0FE2C VA: 0xA0FE2C Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA0FEE8 Offset: 0xA0FEE8 VA: 0xA0FEE8
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class LoadingScene.<LoadCo>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8009
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LoadingScene <>4__this; // 0x20
	private AsyncOperation <operation>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA10108 Offset: 0xA10108 VA: 0xA10108
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA101E0 Offset: 0xA101E0 VA: 0xA101E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA101E4 Offset: 0xA101E4 VA: 0xA101E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA1033C Offset: 0xA1033C VA: 0xA1033C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA10344 Offset: 0xA10344 VA: 0xA10344 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA10384 Offset: 0xA10384 VA: 0xA10384 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class LoadingScene.<WaitCo>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8010
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LoadingScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA101A4 Offset: 0xA101A4 VA: 0xA101A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA1038C Offset: 0xA1038C VA: 0xA1038C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA10390 Offset: 0xA10390 VA: 0xA10390 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA10450 Offset: 0xA10450 VA: 0xA10450 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA10458 Offset: 0xA10458 VA: 0xA10458 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA10498 Offset: 0xA10498 VA: 0xA10498 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class LoadingScene : MonoBehaviour // TypeDefIndex: 8011
{
	// Fields
	public Slider slider; // 0x18
	public float aim; // 0x20
	public float firstTime; // 0x24
	public GameObject[] BGs; // 0x28
	public GameObject bgPanel; // 0x30

	// Methods

	// RVA: 0xA0FEF0 Offset: 0xA0FEF0 VA: 0xA0FEF0
	private void Start() { }

	// RVA: 0xA0FF64 Offset: 0xA0FF64 VA: 0xA0FF64
	private void Update() { }

	[IteratorStateMachine(typeof(LoadingScene.<LoadCo>d__7))]
	// RVA: 0xA10094 Offset: 0xA10094 VA: 0xA10094
	private IEnumerator LoadCo() { }

	[IteratorStateMachine(typeof(LoadingScene.<WaitCo>d__8))]
	// RVA: 0xA10130 Offset: 0xA10130 VA: 0xA10130
	private IEnumerator WaitCo() { }

	// RVA: 0xA10074 Offset: 0xA10074 VA: 0xA10074
	public void Wait() { }

	// RVA: 0xA101CC Offset: 0xA101CC VA: 0xA101CC
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class Lobby.<InitCo>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8012
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA10564 Offset: 0xA10564 VA: 0xA10564
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA11C1C Offset: 0xA11C1C VA: 0xA11C1C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA11C20 Offset: 0xA11C20 VA: 0xA11C20 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA11DD8 Offset: 0xA11DD8 VA: 0xA11DD8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA11DE0 Offset: 0xA11DE0 VA: 0xA11DE0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA11E20 Offset: 0xA11E20 VA: 0xA11E20 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class Lobby : MonoBehaviour // TypeDefIndex: 8013
{
	// Fields
	public GameObject menu; // 0x18
	public GameObject mapScene; // 0x20
	public GameObject quickMatch; // 0x28
	public GameObject roll; // 0x30
	public GameObject tour; // 0x38
	public GameObject credit; // 0x40
	public GameObject map; // 0x48
	public GameObject pos2; // 0x50
	public GameObject pos1; // 0x58
	public GameObject scrollArea; // 0x60
	public GameObject colorM; // 0x68
	public static Lobby instance; // 0x0
	public GameObject backBtn; // 0x70
	public GameObject shopTop; // 0x78
	public SelectCharacters selectCharacters; // 0x80
	public GameObject[] otherBgs; // 0x88
	public TextMeshProUGUI coins; // 0x90
	public TextMeshProUGUI dragonball; // 0x98
	public TextMeshProUGUI wishPriceLabel; // 0xA0
	public TextMeshProUGUI hardTMP; // 0xA8
	public TextMeshProUGUI hardTMP2; // 0xB0
	public int menuCoins; // 0xB8
	public int quickCoins; // 0xBC
	public int dailyRewardCoins; // 0xC0
	public Tournament tournament; // 0xC8
	public Timer timer; // 0xD0
	[Header("Shop")]
	public int gatchaKeys; // 0xD8
	public GameObject notEnoughDbText; // 0xE0

	// Methods

	// RVA: 0xA104A0 Offset: 0xA104A0 VA: 0xA104A0
	public void SetBgsOff() { }

	[IteratorStateMachine(typeof(Lobby.<InitCo>d__29))]
	// RVA: 0xA10504 Offset: 0xA10504 VA: 0xA10504
	private IEnumerator InitCo() { }

	// RVA: 0xA1058C Offset: 0xA1058C VA: 0xA1058C
	public void DeclareList(GameObject placeToDeclare) { }

	// RVA: 0xA1081C Offset: 0xA1081C VA: 0xA1081C
	public void ShowHideCharacters() { }

	// RVA: -1 Offset: -1
	public void ArrayPush<T>(ref T[] table, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xB1FBB0 Offset: 0xB1FBB0 VA: 0xB1FBB0
	|-Lobby.ArrayPush<object>
	|
	|-RVA: 0xB1FC1C Offset: 0xB1FC1C VA: 0xB1FC1C
	|-Lobby.ArrayPush<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0xA0B314 Offset: 0xA0B314 VA: 0xA0B314
	public void UpdateResource() { }

	// RVA: 0xA10A68 Offset: 0xA10A68 VA: 0xA10A68
	private void Start() { }

	// RVA: 0xA10AD4 Offset: 0xA10AD4 VA: 0xA10AD4
	public void StartFunc() { }

	// RVA: 0xA10E5C Offset: 0xA10E5C VA: 0xA10E5C
	public void Back() { }

	// RVA: 0xA1107C Offset: 0xA1107C VA: 0xA1107C
	public void StartSet() { }

	// RVA: 0xA11164 Offset: 0xA11164 VA: 0xA11164
	public bool Check2P() { }

	// RVA: 0xA11180 Offset: 0xA11180 VA: 0xA11180
	public void GoToMenu() { }

	// RVA: 0xA114BC Offset: 0xA114BC VA: 0xA114BC
	public void GoToTour() { }

	// RVA: 0xA115A0 Offset: 0xA115A0 VA: 0xA115A0
	public void GoToLuckyRoll() { }

	// RVA: 0xA116DC Offset: 0xA116DC VA: 0xA116DC
	public void GoToRandom() { }

	// RVA: 0xA11840 Offset: 0xA11840 VA: 0xA11840
	public void GoToMap() { }

	// RVA: 0xA0B9DC Offset: 0xA0B9DC VA: 0xA0B9DC
	public void ShowDbWarnText() { }

	// RVA: 0xA11990 Offset: 0xA11990 VA: 0xA11990
	public void PlaySfx(int sfx) { }

	// RVA: 0xA119EC Offset: 0xA119EC VA: 0xA119EC
	public void GoToCredit() { }

	// RVA: 0xA11A5C Offset: 0xA11A5C VA: 0xA11A5C
	public void SetActiveOff(GameObject gO) { }

	// RVA: 0xA11A78 Offset: 0xA11A78 VA: 0xA11A78
	public void Hard() { }

	// RVA: 0xA11B08 Offset: 0xA11B08 VA: 0xA11B08
	public void HardCheck() { }

	// RVA: 0xA11C14 Offset: 0xA11C14 VA: 0xA11C14
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class Menu.<LoadCo>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8014
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string sceneToLoad; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA12EFC Offset: 0xA12EFC VA: 0xA12EFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA13468 Offset: 0xA13468 VA: 0xA13468 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA1346C Offset: 0xA1346C VA: 0xA1346C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA13544 Offset: 0xA13544 VA: 0xA13544 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA1354C Offset: 0xA1354C VA: 0xA1354C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA1358C Offset: 0xA1358C VA: 0xA1358C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class Menu : MonoBehaviour // TypeDefIndex: 8015
{
	// Fields
	public GameObject[] players; // 0x18
	public static Menu instance; // 0x0
	public GameObject map; // 0x20
	public GameObject selectArea; // 0x28
	public GameObject[] bgs; // 0x30
	public GameObject playBtn; // 0x38
	public GameObject resetBtn; // 0x40
	public GameObject mapBtn; // 0x48
	public GameObject randomBtn; // 0x50
	public GameObject trainBtn; // 0x58
	public GameObject[] dones; // 0x60
	public GameObject loadingScene; // 0x68
	public bool isTraining; // 0x70
	public GameObject menu2; // 0x78
	public RectTransform PIpos1; // 0x80
	public RectTransform donePos1; // 0x88
	public RectTransform donePos2; // 0x90
	public RectTransform resetPos1; // 0x98
	public RectTransform resetPos2; // 0xA0
	[HideInInspector]
	public int matchCoins; // 0xA8
	[HideInInspector]
	public int matchDBs; // 0xAC
	public string mode; // 0xB0
	public int winnerCoin; // 0xB8
	public int silverCoin; // 0xBC
	public int cuCoin; // 0xC0
	public string sceneToLoad; // 0xC8
	public int hard; // 0xD0
	public string[] tourScenes; // 0xD8
	public SpriteRenderer[] scenes; // 0xE0
	public int pQuick; // 0xE8
	public int eQuick; // 0xEC
	public Lobby lobby; // 0xF0
	public SelectCharacters selectCharacters; // 0xF8
	public Tournament tournament; // 0x100
	public GameObject audioManager; // 0x108
	public int sceneIndex; // 0x110
	public float yTouchPos; // 0x114
	public Image sceneAvt; // 0x118
	public Image nextSceneAvt; // 0x120
	public Image preSceneAvt; // 0x128

	// Methods

	// RVA: 0xA11E28 Offset: 0xA11E28 VA: 0xA11E28
	public void TrainBtn() { }

	// RVA: 0xA12200 Offset: 0xA12200 VA: 0xA12200
	public void NextScene() { }

	// RVA: 0xA123A8 Offset: 0xA123A8 VA: 0xA123A8
	public void PreScene() { }

	// RVA: 0xA11350 Offset: 0xA11350 VA: 0xA11350
	public void RandomScene() { }

	// RVA: 0xA12558 Offset: 0xA12558 VA: 0xA12558
	private void Start() { }

	// RVA: 0xA1294C Offset: 0xA1294C VA: 0xA1294C
	public void Play(string scenetoload) { }

	// RVA: 0xA11E34 Offset: 0xA11E34 VA: 0xA11E34
	public void PlayRandom() { }

	// RVA: 0xA12BEC Offset: 0xA12BEC VA: 0xA12BEC
	public void PlayTour() { }

	[IteratorStateMachine(typeof(Menu.<LoadCo>d__48))]
	// RVA: 0xA12E88 Offset: 0xA12E88 VA: 0xA12E88
	private IEnumerator LoadCo(string sceneToLoad) { }

	// RVA: 0xA12F24 Offset: 0xA12F24 VA: 0xA12F24
	public void LoadScene(string sceneToLoad) { }

	// RVA: 0xA12F7C Offset: 0xA12F7C VA: 0xA12F7C
	public void LoadMenu() { }

	// RVA: 0xA130B4 Offset: 0xA130B4 VA: 0xA130B4
	public void Map() { }

	// RVA: 0xA13138 Offset: 0xA13138 VA: 0xA13138
	public void SceneTouch() { }

	// RVA: 0xA131EC Offset: 0xA131EC VA: 0xA131EC
	public void SceneUnTouch(float newY) { }

	// RVA: 0xA132D4 Offset: 0xA132D4 VA: 0xA132D4
	private void Update() { }

	// RVA: 0xA133AC Offset: 0xA133AC VA: 0xA133AC
	public void .ctor() { }
}

// Namespace: 
public class OpenLink : MonoBehaviour // TypeDefIndex: 8016
{
	// Methods

	// RVA: 0xA13594 Offset: 0xA13594 VA: 0xA13594
	public void Open(string link) { }

	// RVA: 0xA135A0 Offset: 0xA135A0 VA: 0xA135A0
	public void .ctor() { }
}

// Namespace: 
public class Parallax : MonoBehaviour // TypeDefIndex: 8017
{
	// Fields
	public float moveSpeed; // 0x18
	public float sizeOneFrame; // 0x1C
	public RectTransform rectTransform; // 0x20
	private Vector2 startPos; // 0x28
	public bool bounce; // 0x30
	public bool isNormal; // 0x31

	// Methods

	// RVA: 0xA135A8 Offset: 0xA135A8 VA: 0xA135A8
	private void Start() { }

	// RVA: 0xA135F4 Offset: 0xA135F4 VA: 0xA135F4
	private void FixedUpdate() { }

	// RVA: 0xA138A0 Offset: 0xA138A0 VA: 0xA138A0
	public void .ctor() { }
}

// Namespace: 
public class Parallax2 : MonoBehaviour // TypeDefIndex: 8018
{
	// Fields
	private Transform cam; // 0x18
	private Vector3 previousCamPos; // 0x20
	public float distanceX; // 0x2C
	public float distanceY; // 0x30
	public float smoothingX; // 0x34
	public float smoothingY; // 0x38

	// Methods

	// RVA: 0xA138A8 Offset: 0xA138A8 VA: 0xA138A8
	private void Awake() { }

	// RVA: 0xA138DC Offset: 0xA138DC VA: 0xA138DC
	private void Update() { }

	// RVA: 0xA13B84 Offset: 0xA13B84 VA: 0xA13B84
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class PauseSystem.<ChallengeNextCo>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8019
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA13E04 Offset: 0xA13E04 VA: 0xA13E04
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA13E5C Offset: 0xA13E5C VA: 0xA13E5C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA13E60 Offset: 0xA13E60 VA: 0xA13E60 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA13FDC Offset: 0xA13FDC VA: 0xA13FDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA13FE4 Offset: 0xA13FE4 VA: 0xA13FE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA14024 Offset: 0xA14024 VA: 0xA14024 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class PauseSystem.<EndCo>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8020
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA13E2C Offset: 0xA13E2C VA: 0xA13E2C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA1402C Offset: 0xA1402C VA: 0xA1402C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA14030 Offset: 0xA14030 VA: 0xA14030 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA14188 Offset: 0xA14188 VA: 0xA14188 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA14190 Offset: 0xA14190 VA: 0xA14190 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA141D0 Offset: 0xA141D0 VA: 0xA141D0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class PauseSystem : MonoBehaviour // TypeDefIndex: 8021
{
	// Fields
	public static PauseSystem instance; // 0x0

	// Methods

	// RVA: 0xA13B94 Offset: 0xA13B94 VA: 0xA13B94
	private void Awake() { }

	// RVA: 0xA13BEC Offset: 0xA13BEC VA: 0xA13BEC
	private void Update() { }

	// RVA: 0xA13C10 Offset: 0xA13C10 VA: 0xA13C10
	public void Pause() { }

	// RVA: 0xA0DCC0 Offset: 0xA0DCC0 VA: 0xA0DCC0
	public void End() { }

	// RVA: 0xA0DD38 Offset: 0xA0DD38 VA: 0xA0DD38
	public void ChallengeNext() { }

	[IteratorStateMachine(typeof(PauseSystem.<ChallengeNextCo>d__6))]
	// RVA: 0xA13DA4 Offset: 0xA13DA4 VA: 0xA13DA4
	private IEnumerator ChallengeNextCo() { }

	[IteratorStateMachine(typeof(PauseSystem.<EndCo>d__7))]
	// RVA: 0xA13D44 Offset: 0xA13D44 VA: 0xA13D44
	private IEnumerator EndCo() { }

	// RVA: 0xA13E54 Offset: 0xA13E54 VA: 0xA13E54
	public void .ctor() { }
}

// Namespace: 
public class PlayAudio : MonoBehaviour // TypeDefIndex: 8022
{
	// Fields
	public bool playAudioWhenEnter; // 0x18
	public bool random; // 0x19
	public bool onEnable; // 0x1A
	public int sfxToPlay; // 0x1C
	public int start; // 0x20
	public int end; // 0x24

	// Methods

	// RVA: 0xA141D8 Offset: 0xA141D8 VA: 0xA141D8
	private void Start() { }

	// RVA: 0xA14388 Offset: 0xA14388 VA: 0xA14388
	private void OnEnable() { }

	// RVA: 0xA1423C Offset: 0xA1423C VA: 0xA1423C
	public void PlaySFX(int sfxToPlay) { }

	// RVA: 0xA143CC Offset: 0xA143CC VA: 0xA143CC
	public void PlaySFXAdjust(int sfxToPlay) { }

	// RVA: 0xA1421C Offset: 0xA1421C VA: 0xA1421C
	public void PlaySFXRandom(int start, int end) { }

	// RVA: 0xA14484 Offset: 0xA14484 VA: 0xA14484
	public void PlaySFXRandomWithoutPara() { }

	// RVA: 0xA144A4 Offset: 0xA144A4 VA: 0xA144A4
	public void StopAudio(int sfxToStop) { }

	// RVA: 0xA14500 Offset: 0xA14500 VA: 0xA14500
	public void .ctor() { }
}

// Namespace: 
public class PlayAudioWhenEnter : StateMachineBehaviour // TypeDefIndex: 8023
{
	// Fields
	public int sfxToPlay; // 0x18
	public bool dontStopWhenExit; // 0x1C

	// Methods

	// RVA: 0xA14508 Offset: 0xA14508 VA: 0xA14508 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA14564 Offset: 0xA14564 VA: 0xA14564 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA145D4 Offset: 0xA145D4 VA: 0xA145D4
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class PlayerAnim.<KameCo>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8024
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlayerAnim <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA14EE4 Offset: 0xA14EE4 VA: 0xA14EE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA155B8 Offset: 0xA155B8 VA: 0xA155B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA155BC Offset: 0xA155BC VA: 0xA155BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA1569C Offset: 0xA1569C VA: 0xA1569C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA156A4 Offset: 0xA156A4 VA: 0xA156A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA156E4 Offset: 0xA156E4 VA: 0xA156E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class PlayerAnim.<DisableControlCo>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8025
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlayerAnim <>4__this; // 0x20
	public float disableTime; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA150B0 Offset: 0xA150B0 VA: 0xA150B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA156EC Offset: 0xA156EC VA: 0xA156EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA156F0 Offset: 0xA156F0 VA: 0xA156F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA157EC Offset: 0xA157EC VA: 0xA157EC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA157F4 Offset: 0xA157F4 VA: 0xA157F4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA15834 Offset: 0xA15834 VA: 0xA15834 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class PlayerAnim.<WaitToDisableControlCo>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8026
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlayerAnim <>4__this; // 0x20
	public float disableTime; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA150D8 Offset: 0xA150D8 VA: 0xA150D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA1583C Offset: 0xA1583C VA: 0xA1583C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA15840 Offset: 0xA15840 VA: 0xA15840 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA15908 Offset: 0xA15908 VA: 0xA15908 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA15910 Offset: 0xA15910 VA: 0xA15910 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA15950 Offset: 0xA15950 VA: 0xA15950 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class PlayerAnim.<WaitToDisableControlWithoutMoveCo>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8027
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlayerAnim <>4__this; // 0x20
	public float disableTime; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA15184 Offset: 0xA15184 VA: 0xA15184
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA15958 Offset: 0xA15958 VA: 0xA15958 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA1595C Offset: 0xA1595C VA: 0xA1595C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA15A50 Offset: 0xA15A50 VA: 0xA15A50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA15A58 Offset: 0xA15A58 VA: 0xA15A58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA15A98 Offset: 0xA15A98 VA: 0xA15A98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class PlayerAnim : MonoBehaviour // TypeDefIndex: 8028
{
	// Fields
	private Animator anim; // 0x18
	private bool firstLoad; // 0x20

	// Methods

	// RVA: 0xA145DC Offset: 0xA145DC VA: 0xA145DC
	private void Awake() { }

	// RVA: 0xA14634 Offset: 0xA14634 VA: 0xA14634
	public void SetAnim(Animator newAnim) { }

	// RVA: 0xA1463C Offset: 0xA1463C VA: 0xA1463C
	private void Start() { }

	// RVA: 0xA14758 Offset: 0xA14758 VA: 0xA14758
	public Animator MainAnim() { }

	// RVA: 0xA14760 Offset: 0xA14760 VA: 0xA14760
	public void Attack1_1() { }

	// RVA: 0xA147B4 Offset: 0xA147B4 VA: 0xA147B4
	public void Attack1_2() { }

	// RVA: 0xA14808 Offset: 0xA14808 VA: 0xA14808
	public void Attack1_3() { }

	// RVA: 0xA1485C Offset: 0xA1485C VA: 0xA1485C
	public void Attack1_4() { }

	// RVA: 0xA148B0 Offset: 0xA148B0 VA: 0xA148B0
	public void PowerUp() { }

	// RVA: 0xA14908 Offset: 0xA14908 VA: 0xA14908
	public void PowerOff() { }

	// RVA: 0xA14960 Offset: 0xA14960 VA: 0xA14960
	public void SetMoveSpeed(float moveSpeed) { }

	// RVA: 0xA149C4 Offset: 0xA149C4 VA: 0xA149C4
	public void SetYVelo(float yVelo) { }

	// RVA: 0xA14A28 Offset: 0xA14A28 VA: 0xA14A28
	public void SetHurtTrue(bool isPunch) { }

	// RVA: 0xA14ACC Offset: 0xA14ACC VA: 0xA14ACC
	public void SetHurtFalse() { }

	// RVA: 0xA0DC60 Offset: 0xA0DC60 VA: 0xA0DC60
	public void KnockDown_Anim() { }

	// RVA: 0xA14B9C Offset: 0xA14B9C VA: 0xA14B9C
	public void Skill_Forward_Shot_Anim() { }

	// RVA: 0xA14BF0 Offset: 0xA14BF0 VA: 0xA14BF0
	public void Skill_EnergyBall_Anim() { }

	// RVA: 0xA14C44 Offset: 0xA14C44 VA: 0xA14C44
	public void Skill_SelfDestroy_Anim() { }

	// RVA: 0xA0DAD8 Offset: 0xA0DAD8 VA: 0xA0DAD8
	public bool CanControl() { }

	// RVA: 0xA14700 Offset: 0xA14700 VA: 0xA14700
	public void DisableControl() { }

	// RVA: 0xA14B2C Offset: 0xA14B2C VA: 0xA14B2C
	public void EnableControl() { }

	// RVA: 0xA14D00 Offset: 0xA14D00 VA: 0xA14D00
	public void Skill2_Anim() { }

	// RVA: 0xA14D54 Offset: 0xA14D54 VA: 0xA14D54
	public void Kame_Anim() { }

	// RVA: 0xA14E38 Offset: 0xA14E38 VA: 0xA14E38
	public void KameOff_Anim() { }

	// RVA: 0xA0FA6C Offset: 0xA0FA6C VA: 0xA0FA6C
	public void KameEnd_Anim() { }

	// RVA: 0xA14CA4 Offset: 0xA14CA4 VA: 0xA14CA4
	public void SelfDestroy(bool selfDestroy) { }

	// RVA: 0xA14E90 Offset: 0xA14E90 VA: 0xA14E90
	public void ResetKameTrigger() { }

	[IteratorStateMachine(typeof(PlayerAnim.<KameCo>d__29))]
	// RVA: 0xA14DC4 Offset: 0xA14DC4 VA: 0xA14DC4
	private IEnumerator KameCo() { }

	// RVA: 0xA14F0C Offset: 0xA14F0C VA: 0xA14F0C
	public void Skill0_anim(float dashTime, bool isTele) { }

	[IteratorStateMachine(typeof(PlayerAnim.<DisableControlCo>d__31))]
	// RVA: 0xA1502C Offset: 0xA1502C VA: 0xA1502C
	private IEnumerator DisableControlCo(float disableTime) { }

	[IteratorStateMachine(typeof(PlayerAnim.<WaitToDisableControlCo>d__32))]
	// RVA: 0xA14FA8 Offset: 0xA14FA8 VA: 0xA14FA8
	private IEnumerator WaitToDisableControlCo(float disableTime) { }

	[IteratorStateMachine(typeof(PlayerAnim.<WaitToDisableControlWithoutMoveCo>d__33))]
	// RVA: 0xA15100 Offset: 0xA15100 VA: 0xA15100
	private IEnumerator WaitToDisableControlWithoutMoveCo(float disableTime) { }

	// RVA: 0xA0DFA4 Offset: 0xA0DFA4 VA: 0xA0DFA4
	public bool CompareCurrentState(string nameToCompare) { }

	// RVA: 0xA0FE90 Offset: 0xA0FE90 VA: 0xA0FE90
	public void SetKnockDownAlready() { }

	// RVA: 0xA151AC Offset: 0xA151AC VA: 0xA151AC
	public bool GetKnockDown() { }

	// RVA: 0xA15200 Offset: 0xA15200 VA: 0xA15200
	public void SetForwardShot(bool b) { }

	// RVA: 0xA1525C Offset: 0xA1525C VA: 0xA1525C
	public void SetEnergyBall(bool b) { }

	// RVA: 0xA152B8 Offset: 0xA152B8 VA: 0xA152B8
	public void SetShieldStart(bool b) { }

	// RVA: 0xA15314 Offset: 0xA15314 VA: 0xA15314
	public void SetMultiFire(bool b) { }

	// RVA: 0xA15370 Offset: 0xA15370 VA: 0xA15370
	public void SetSelfDestroyStart(bool b) { }

	// RVA: 0xA153CC Offset: 0xA153CC VA: 0xA153CC
	public void Combo_Anim() { }

	// RVA: 0xA15420 Offset: 0xA15420 VA: 0xA15420
	public void Jump() { }

	// RVA: 0xA0ECD4 Offset: 0xA0ECD4 VA: 0xA0ECD4
	public void JumpAlreadyStart() { }

	// RVA: 0xA0EDF8 Offset: 0xA0EDF8 VA: 0xA0EDF8
	public void SetJumping_Off(bool tf) { }

	// RVA: 0xA15478 Offset: 0xA15478 VA: 0xA15478
	public void StartSkill3() { }

	// RVA: 0xA154F8 Offset: 0xA154F8 VA: 0xA154F8
	public void Skill3Off() { }

	// RVA: 0xA15550 Offset: 0xA15550 VA: 0xA15550
	public void ResetSKill3() { }

	// RVA: 0xA155A8 Offset: 0xA155A8 VA: 0xA155A8
	public void .ctor() { }
}

// Namespace: 
private enum PlayerAttack.AttackTrigger // TypeDefIndex: 8029
{
	// Fields
	public int value__; // 0x0
	public const PlayerAttack.AttackTrigger NONE = 0;
	public const PlayerAttack.AttackTrigger ATTACK1_1 = 1;
	public const PlayerAttack.AttackTrigger ATTACK1_2 = 2;
	public const PlayerAttack.AttackTrigger ATTACK1_3 = 3;
	public const PlayerAttack.AttackTrigger ATTACK1_4 = 4;
}

// Namespace: 
public class PlayerAttack : MonoBehaviour // TypeDefIndex: 8030
{
	// Fields
	public static PlayerAttack instance; // 0x0
	private float comboMaxTime; // 0x18
	private float comboCounter; // 0x1C
	private float apCounter; // 0x20
	private float punchCounter; // 0x24
	private bool isCombo; // 0x28
	private PlayerAnim anim; // 0x30
	private PlayerAttack.AttackTrigger currentComboState; // 0x38
	private TagManager tagManager; // 0x40
	private PlayerMovement playerMovement; // 0x48
	protected GameObject attackPoint; // 0x50
	private GameObject enemy; // 0x58
	private SkillManager skillManager; // 0x60
	private CombatFunc combatFunc; // 0x68
	[Header("Ki")]
	public HealthManager healthManager; // 0x70

	// Methods

	// RVA: 0xA15AA0 Offset: 0xA15AA0 VA: 0xA15AA0
	public void SetEnemy(GameObject newEnemy) { }

	// RVA: 0xA15AA8 Offset: 0xA15AA8 VA: 0xA15AA8
	private void Awake() { }

	// RVA: 0xA15B00 Offset: 0xA15B00 VA: 0xA15B00
	private void Start() { }

	// RVA: 0xA15D78 Offset: 0xA15D78 VA: 0xA15D78
	public GameObject GetAttackPoint() { }

	// RVA: 0xA15D80 Offset: 0xA15D80 VA: 0xA15D80
	private void Update() { }

	// RVA: 0xA16268 Offset: 0xA16268 VA: 0xA16268
	public void AddComboCounter() { }

	// RVA: 0xA16254 Offset: 0xA16254 VA: 0xA16254
	public void ResetCombo() { }

	// RVA: 0xA162E8 Offset: 0xA162E8 VA: 0xA162E8
	public void SetKnockDownTag() { }

	// RVA: 0xA1630C Offset: 0xA1630C VA: 0xA1630C
	public void SetKnockDownTagOff() { }

	// RVA: 0xA16330 Offset: 0xA16330 VA: 0xA16330
	public float PlayerRotZ() { }

	// RVA: 0xA1637C Offset: 0xA1637C VA: 0xA1637C
	public float FollowEnemyRotZ(Transform originPoint) { }

	// RVA: 0xA163F0 Offset: 0xA163F0 VA: 0xA163F0
	public void Ki_PowerUp() { }

	// RVA: 0xA1645C Offset: 0xA1645C VA: 0xA1645C
	public void Ki_Attack() { }

	// RVA: 0xA15FA8 Offset: 0xA15FA8 VA: 0xA15FA8
	public void Attack() { }

	// RVA: 0xA16204 Offset: 0xA16204 VA: 0xA16204
	public void PowerUp_PAttack() { }

	// RVA: 0xA165B0 Offset: 0xA165B0 VA: 0xA165B0
	public void PowerOff_PAttack() { }

	// RVA: 0xA165C8 Offset: 0xA165C8 VA: 0xA165C8
	public void SetAnim(PlayerAnim newAnim) { }

	// RVA: 0xA165D0 Offset: 0xA165D0 VA: 0xA165D0
	public void .ctor() { }
}

// Namespace: 
public class PlayerMovement : MonoBehaviour // TypeDefIndex: 8031
{
	// Fields
	private PlayerAnim anim; // 0x18
	private float moveSpeed; // 0x20
	private GameObject enemy; // 0x28
	public float turnSpeed; // 0x30
	private float angle; // 0x34
	private SkillManager skillManager; // 0x38
	private CombatFunc combatFunc; // 0x40
	[Header("Joystick")]
	private Joystick joystick; // 0x48
	public Rigidbody2D theRB; // 0x50
	[HideInInspector]
	[Header("After-Image")]
	public float afterImageCounter; // 0x58
	[HideInInspector]
	[Header("KnockBack")]
	public bool knockBack; // 0x5C
	[HideInInspector]
	[Header("KnockBack")]
	public bool bounced; // 0x5D
	[HideInInspector]
	public float knockBackCounter; // 0x60
	[Header("Hurt")]
	private bool hurt; // 0x64
	[Header("Hurt")]
	private bool stun; // 0x65
	private float hurtCounter; // 0x68
	private float attackCounter; // 0x6C
	public bool isPlayer; // 0x70
	[Header("Forward_Attack")]
	[HideInInspector]
	public float forwardAtkCounter; // 0x74

	// Methods

	// RVA: 0xA165E4 Offset: 0xA165E4 VA: 0xA165E4
	public void ChangeMoveSpeedByRate(float rate) { }

	// RVA: 0xA165F4 Offset: 0xA165F4 VA: 0xA165F4
	public void SetMoveSpeed(float targetSpeed) { }

	// RVA: 0xA165FC Offset: 0xA165FC VA: 0xA165FC
	public float GetMoveSpeed() { }

	// RVA: 0xA16604 Offset: 0xA16604 VA: 0xA16604
	public void SetEnemy(GameObject newEnemy) { }

	// RVA: 0xA1660C Offset: 0xA1660C VA: 0xA1660C
	private void Start() { }

	// RVA: 0xA164AC Offset: 0xA164AC VA: 0xA164AC
	public void SetAttackCounter() { }

	// RVA: 0xA1696C Offset: 0xA1696C VA: 0xA1696C
	private void Update() { }

	// RVA: 0xA16A2C Offset: 0xA16A2C VA: 0xA16A2C
	private void FixedUpdate() { }

	// RVA: 0xA16238 Offset: 0xA16238 VA: 0xA16238
	public void Dash() { }

	// RVA: 0xA17BA0 Offset: 0xA17BA0 VA: 0xA17BA0
	public void SuperTele() { }

	// RVA: 0xA17BBC Offset: 0xA17BBC VA: 0xA17BBC
	public void RotaFollowEnemy() { }

	// RVA: 0xA17DB0 Offset: 0xA17DB0 VA: 0xA17DB0
	public void RotFollowJoystick() { }

	// RVA: 0xA17E7C Offset: 0xA17E7C VA: 0xA17E7C
	public void SetKnockBack() { }

	// RVA: 0xA17FF0 Offset: 0xA17FF0 VA: 0xA17FF0
	public float FollowEnemyRotZByVector3(Vector3 attackpoint) { }

	// RVA: 0xA0D638 Offset: 0xA0D638 VA: 0xA0D638
	public void SetHurt(bool isPunch) { }

	// RVA: 0xA0DB2C Offset: 0xA0DB2C VA: 0xA0DB2C
	public void SetHurtStun(bool isPunch) { }

	// RVA: 0xA17A40 Offset: 0xA17A40 VA: 0xA17A40
	private void Flip() { }

	// RVA: 0xA178E0 Offset: 0xA178E0 VA: 0xA178E0
	private void FlipReverse() { }

	// RVA: 0xA167D4 Offset: 0xA167D4 VA: 0xA167D4
	public void FlipToEnemy() { }

	// RVA: 0xA18058 Offset: 0xA18058 VA: 0xA18058
	public void .ctor() { }
}

// Namespace: 
public class PowerUpButton : MonoBehaviour // TypeDefIndex: 8032
{
	// Fields
	private PlayerAttack playerAtk; // 0x18
	public bool pressing; // 0x20

	// Methods

	// RVA: 0xA18060 Offset: 0xA18060 VA: 0xA18060
	private void Start() { }

	// RVA: 0xA180DC Offset: 0xA180DC VA: 0xA180DC
	public void BtnDown() { }

	// RVA: 0xA181BC Offset: 0xA181BC VA: 0xA181BC
	public void BtnUp() { }

	// RVA: 0xA182A4 Offset: 0xA182A4 VA: 0xA182A4
	public void .ctor() { }
}

// Namespace: 
public class PowerUpExit : StateMachineBehaviour // TypeDefIndex: 8033
{
	// Fields
	private GameObject dust; // 0x18

	// Methods

	// RVA: 0xA182AC Offset: 0xA182AC VA: 0xA182AC Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18430 Offset: 0xA18430 VA: 0xA18430 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18530 Offset: 0xA18530 VA: 0xA18530
	public void .ctor() { }
}

// Namespace: 
public class Quest : MonoBehaviour // TypeDefIndex: 8034
{
	// Fields
	public GameObject table; // 0x18

	// Methods

	// RVA: 0xA18538 Offset: 0xA18538 VA: 0xA18538
	public void Play(GameObject enemy) { }

	// RVA: 0xA18608 Offset: 0xA18608 VA: 0xA18608
	public void Click() { }

	// RVA: 0xA1863C Offset: 0xA1863C VA: 0xA1863C
	public void .ctor() { }
}

// Namespace: 
public class RandomAnim : MonoBehaviour // TypeDefIndex: 8035
{
	// Fields
	public Vector2 xPos; // 0x18
	public Vector2 yPos; // 0x20
	public Sprite[] sprites; // 0x28

	// Methods

	// RVA: 0xA18644 Offset: 0xA18644 VA: 0xA18644
	private void Start() { }

	// RVA: 0xA18708 Offset: 0xA18708 VA: 0xA18708
	public void RandomXPos() { }

	// RVA: 0xA18810 Offset: 0xA18810 VA: 0xA18810
	public void RandomPos() { }

	// RVA: 0xA18970 Offset: 0xA18970 VA: 0xA18970
	public void RandomSprite() { }

	// RVA: 0xA18A04 Offset: 0xA18A04 VA: 0xA18A04
	public void .ctor() { }
}

// Namespace: 
public class RandomRot : MonoBehaviour // TypeDefIndex: 8036
{
	// Methods

	// RVA: 0xA18A0C Offset: 0xA18A0C VA: 0xA18A0C
	private void Start() { }

	// RVA: 0xA18A94 Offset: 0xA18A94 VA: 0xA18A94
	public void .ctor() { }
}

// Namespace: 
public class Ready : StateMachineBehaviour // TypeDefIndex: 8037
{
	// Methods

	// RVA: 0xA18A9C Offset: 0xA18A9C VA: 0xA18A9C Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18AA8 Offset: 0xA18AA8 VA: 0xA18AA8 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18AB4 Offset: 0xA18AB4 VA: 0xA18AB4
	public void .ctor() { }
}

// Namespace: 
public class ReleaseKameWhenEnter : StateMachineBehaviour // TypeDefIndex: 8038
{
	// Fields
	public bool isSkill3; // 0x18

	// Methods

	// RVA: 0xA18ABC Offset: 0xA18ABC VA: 0xA18ABC Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18B3C Offset: 0xA18B3C VA: 0xA18B3C
	public void .ctor() { }
}

// Namespace: 
public class ResetAttackPoint : StateMachineBehaviour // TypeDefIndex: 8039
{
	// Fields
	public bool whenEnter; // 0x18
	public bool whenExit; // 0x19

	// Methods

	// RVA: 0xA18B44 Offset: 0xA18B44 VA: 0xA18B44 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18BC4 Offset: 0xA18BC4 VA: 0xA18BC4 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18C44 Offset: 0xA18C44 VA: 0xA18C44
	public void .ctor() { }
}

// Namespace: 
public class ResetKameTriggerWhenEnter : StateMachineBehaviour // TypeDefIndex: 8040
{
	// Methods

	// RVA: 0xA18C4C Offset: 0xA18C4C VA: 0xA18C4C Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA18CA4 Offset: 0xA18CA4 VA: 0xA18CA4
	public void .ctor() { }
}

// Namespace: 
public class RewardAds : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener // TypeDefIndex: 8041
{
	// Fields
	public Button _showAdButton; // 0x18
	[SerializeField]
	private string _androidAdUnitId; // 0x20
	[SerializeField]
	private string _iOSAdUnitId; // 0x28
	private string _adUnitId; // 0x30
	public static RewardAds instance; // 0x0
	public UIController uiController; // 0x38
	public bool isX2; // 0x40
	public bool loaded; // 0x41
	public GameObject loadFailDialog; // 0x48
	public GameObject loadingDialog; // 0x50

	// Methods

	// RVA: 0xA18CAC Offset: 0xA18CAC VA: 0xA18CAC
	private void Start() { }

	// RVA: 0xA18DF8 Offset: 0xA18DF8 VA: 0xA18DF8
	public void StartCheck() { }

	// RVA: 0xA11D28 Offset: 0xA11D28 VA: 0xA11D28
	public void LoadAd() { }

	// RVA: 0xA18E18 Offset: 0xA18E18 VA: 0xA18E18
	public void AdsNotLoadedYet() { }

	// RVA: 0xA18FA0 Offset: 0xA18FA0 VA: 0xA18FA0 Slot: 4
	public void OnUnityAdsAdLoaded(string adUnitId) { }

	// RVA: 0xA18F04 Offset: 0xA18F04 VA: 0xA18F04
	public void ShowAd() { }

	// RVA: 0xA19094 Offset: 0xA19094 VA: 0xA19094
	public void ShowAdWithX2() { }

	// RVA: 0xA19130 Offset: 0xA19130 VA: 0xA19130 Slot: 9
	public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState) { }

	// RVA: 0xA19318 Offset: 0xA19318 VA: 0xA19318 Slot: 5
	public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message) { }

	// RVA: 0xA19368 Offset: 0xA19368 VA: 0xA19368 Slot: 6
	public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message) { }

	// RVA: 0xA19398 Offset: 0xA19398 VA: 0xA19398 Slot: 7
	public void OnUnityAdsShowStart(string adUnitId) { }

	// RVA: 0xA1939C Offset: 0xA1939C VA: 0xA1939C Slot: 8
	public void OnUnityAdsShowClick(string adUnitId) { }

	// RVA: 0xA193A0 Offset: 0xA193A0 VA: 0xA193A0
	private void OnDestroy() { }

	// RVA: 0xA193C4 Offset: 0xA193C4 VA: 0xA193C4
	public void .ctor() { }
}

// Namespace: 
public static class SaveSystem // TypeDefIndex: 8042
{
	// Methods

	// RVA: 0xA0AEF4 Offset: 0xA0AEF4 VA: 0xA0AEF4
	public static void Save(GetData getData) { }

	// RVA: 0xA0B0E4 Offset: 0xA0B0E4 VA: 0xA0B0E4
	public static Data Load() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class ScaleHz.<StartScaleCo>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8043
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ScaleHz <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA195A8 Offset: 0xA195A8 VA: 0xA195A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA195D8 Offset: 0xA195D8 VA: 0xA195D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA195DC Offset: 0xA195DC VA: 0xA195DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA196D0 Offset: 0xA196D0 VA: 0xA196D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA196D8 Offset: 0xA196D8 VA: 0xA196D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA19718 Offset: 0xA19718 VA: 0xA19718 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class ScaleHz : MonoBehaviour // TypeDefIndex: 8044
{
	// Fields
	public float scale; // 0x18
	public float accomTime; // 0x1C
	public bool hasScaleY; // 0x20
	public float time; // 0x24
	private Vector3 v; // 0x28
	private float counter; // 0x34
	private Vector2 startScale; // 0x38
	private bool odd; // 0x40
	private bool stop; // 0x41
	private bool started; // 0x42

	// Methods

	// RVA: 0xA19448 Offset: 0xA19448 VA: 0xA19448
	private void Start() { }

	// RVA: 0xA194DC Offset: 0xA194DC VA: 0xA194DC
	private void Update() { }

	// RVA: 0xA0FAC8 Offset: 0xA0FAC8 VA: 0xA0FAC8
	public void Stop() { }

	[IteratorStateMachine(typeof(ScaleHz.<StartScaleCo>d__13))]
	// RVA: 0xA19468 Offset: 0xA19468 VA: 0xA19468
	private IEnumerator StartScaleCo() { }

	// RVA: 0xA195D0 Offset: 0xA195D0 VA: 0xA195D0
	public void .ctor() { }
}

// Namespace: 
public class SelectCharacters : MonoBehaviour // TypeDefIndex: 8045
{
	// Fields
	public static SelectCharacters instance; // 0x0
	public SelectMenu[] characterCards; // 0x18
	public GameObject charactersList; // 0x20
	public GameObject[] characters; // 0x28
	public GameObject granolah; // 0x30
	public Button[] characterButtons; // 0x38
	public GameObject[] players; // 0x40
	public Button[] selectButtons; // 0x48
	private int characterCounter; // 0x50
	public int counter; // 0x54
	public Tournament tourScene; // 0x58
	public Image[] PIs; // 0x60
	public int col; // 0x68
	public int dis; // 0x6C
	[HideInInspector]
	public float oWidth; // 0x70
	[HideInInspector]
	public float oHeight; // 0x74
	[HideInInspector]
	public float width; // 0x78
	[HideInInspector]
	public float height; // 0x7C
	public float scale; // 0x80
	public float topPos; // 0x84
	public Menu menu; // 0x88

	// Methods

	// RVA: 0xA19720 Offset: 0xA19720 VA: 0xA19720
	public void DeclareList() { }

	// RVA: 0xA127E8 Offset: 0xA127E8 VA: 0xA127E8
	public void StartFunc() { }

	// RVA: 0xA19A44 Offset: 0xA19A44 VA: 0xA19A44
	public void Player_Selected(int count) { }

	// RVA: 0xA19FD4 Offset: 0xA19FD4 VA: 0xA19FD4
	public void ResetSelect() { }

	// RVA: 0xA10B90 Offset: 0xA10B90 VA: 0xA10B90
	public void ResetAll() { }

	// RVA: 0xA1A0E4 Offset: 0xA1A0E4 VA: 0xA1A0E4
	public void RandomE() { }

	// RVA: 0xA1A324 Offset: 0xA1A324 VA: 0xA1A324
	public void .ctor() { }
}

// Namespace: 
public class SelectMenu : MonoBehaviour // TypeDefIndex: 8046
{
	// Fields
	public UIElement characterUI; // 0x18
	public Image sprite; // 0x20
	public Button button; // 0x28
	public GameObject lockBtn; // 0x30
	public GameObject lockIcon; // 0x38
	public GameObject warnText; // 0x40
	[HideInInspector]
	public int price; // 0x48
	public TextMeshProUGUI priceLabel; // 0x50
	public GameObject inforBtn; // 0x58
	public float hpPoint; // 0x60
	public float fxPoint; // 0x64
	public float kiPoint; // 0x68
	public float dmgPoint; // 0x6C
	public SkillManager skm; // 0x70

	// Methods

	// RVA: 0xA1B3E8 Offset: 0xA1B3E8 VA: 0xA1B3E8
	private void Start() { }

	// RVA: 0xA1BD44 Offset: 0xA1BD44 VA: 0xA1BD44
	private void OnEnable() { }

	// RVA: 0xA1BD48 Offset: 0xA1BD48 VA: 0xA1BD48
	public void InforTable() { }

	// RVA: 0xA1BDBC Offset: 0xA1BDBC VA: 0xA1BDBC
	public void Table(bool on) { }

	// RVA: 0xA1B854 Offset: 0xA1B854 VA: 0xA1B854
	public void Check() { }

	// RVA: 0xA1BE30 Offset: 0xA1BE30 VA: 0xA1BE30
	public void Select() { }

	// RVA: 0xA1C3D4 Offset: 0xA1C3D4 VA: 0xA1C3D4
	public void LockClick() { }

	// RVA: 0xA1C454 Offset: 0xA1C454 VA: 0xA1C454
	public void LockAll() { }

	// RVA: 0xA1C4B4 Offset: 0xA1C4B4 VA: 0xA1C4B4
	public void .ctor() { }
}

// Namespace: 
public class SelfDestroyBall : MonoBehaviour // TypeDefIndex: 8047
{
	// Fields
	public float raiseSpeed; // 0x18
	public float slowSpeed; // 0x1C
	public float accomTime; // 0x20
	public GameObject hitFx; // 0x28
	public GameObject explodeFx; // 0x30
	public bool isMultiDmg; // 0x38
	public bool instantAccom; // 0x39
	public bool noExplodeFx; // 0x3A
	private GameObject enemy; // 0x40
	public float biggerScale; // 0x48
	private Vector3 biggerVec; // 0x4C
	private Collider2D col; // 0x58
	public float periodTime; // 0x60
	private float periodCounter; // 0x64
	public bool hasSprite; // 0x68
	public GameObject sprite; // 0x70
	public Transform[] setParentNullOnStart; // 0x78
	public PlayerAnim parentAnim; // 0x80

	// Methods

	// RVA: 0xA1C4BC Offset: 0xA1C4BC VA: 0xA1C4BC
	private void Start() { }

	// RVA: 0xA1C784 Offset: 0xA1C784 VA: 0xA1C784
	private void FixedUpdate() { }

	// RVA: 0xA1CC84 Offset: 0xA1CC84 VA: 0xA1CC84
	private void Update() { }

	// RVA: 0xA1CCB8 Offset: 0xA1CCB8 VA: 0xA1CCB8
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA1CA64 Offset: 0xA1CA64 VA: 0xA1CA64
	public void DestroyThisNow() { }

	// RVA: 0xA1CF30 Offset: 0xA1CF30 VA: 0xA1CF30
	public void .ctor() { }
}

// Namespace: 
public class SetActive : MonoBehaviour // TypeDefIndex: 8048
{
	// Fields
	public bool enableAnimOnEnable; // 0x18
	public Animator anim; // 0x20

	// Methods

	// RVA: 0xA1CF38 Offset: 0xA1CF38 VA: 0xA1CF38
	public void SSetActive() { }

	// RVA: 0xA1CF5C Offset: 0xA1CF5C VA: 0xA1CF5C
	public void ObjSetActive(GameObject obj) { }

	// RVA: 0xA1CF90 Offset: 0xA1CF90 VA: 0xA1CF90
	public void SSeAlpha(CanvasGroup objToSet) { }

	// RVA: 0xA1CFC4 Offset: 0xA1CFC4 VA: 0xA1CFC4
	private void OnEnable() { }

	// RVA: 0xA1CFF4 Offset: 0xA1CFF4 VA: 0xA1CFF4
	public void .ctor() { }
}

// Namespace: 
public class SetKameFalseWhenEnter : StateMachineBehaviour // TypeDefIndex: 8049
{
	// Methods

	// RVA: 0xA1CFFC Offset: 0xA1CFFC VA: 0xA1CFFC Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA1D058 Offset: 0xA1D058 VA: 0xA1D058
	public void .ctor() { }
}

// Namespace: 
public class SetKnockDownOffWhenExit : StateMachineBehaviour // TypeDefIndex: 8050
{
	// Fields
	private PlayerAttack playerAttack; // 0x18
	private EnemyAI enemyAI; // 0x20

	// Methods

	// RVA: 0xA1D060 Offset: 0xA1D060 VA: 0xA1D060 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA1D164 Offset: 0xA1D164 VA: 0xA1D164 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA1D1F4 Offset: 0xA1D1F4 VA: 0xA1D1F4
	public void .ctor() { }
}

// Namespace: 
public class SetXVelZero : StateMachineBehaviour // TypeDefIndex: 8051
{
	// Methods

	// RVA: 0xA1D1FC Offset: 0xA1D1FC VA: 0xA1D1FC Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA1D29C Offset: 0xA1D29C VA: 0xA1D29C
	public void .ctor() { }
}

// Namespace: 
public class SkillContainer : MonoBehaviour // TypeDefIndex: 8052
{
	// Fields
	public GameObject explodeFx; // 0x18
	[HideInInspector]
	public bool stop; // 0x20
	private GameObject enemy; // 0x28
	public bool hasSprite; // 0x30
	public bool desAnyECol; // 0x31
	public GameObject sprite; // 0x38
	public GameObject energyBall; // 0x40
	public GameObject kameLine; // 0x48
	public GameObject attackPoint; // 0x50

	// Methods

	// RVA: 0xA1D2A4 Offset: 0xA1D2A4 VA: 0xA1D2A4
	private void Start() { }

	// RVA: 0xA1D530 Offset: 0xA1D530 VA: 0xA1D530
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA1D6EC Offset: 0xA1D6EC VA: 0xA1D6EC
	public void End() { }

	// RVA: 0xA1D8E4 Offset: 0xA1D8E4 VA: 0xA1D8E4
	public void DestroyWhenOut() { }

	// RVA: 0xA1DB48 Offset: 0xA1DB48 VA: 0xA1DB48
	public void Release_Skill_EnergyBall() { }

	// RVA: 0xA1DF7C Offset: 0xA1DF7C VA: 0xA1DF7C
	public void Release_Kame() { }

	// RVA: 0xA1D398 Offset: 0xA1D398 VA: 0xA1D398
	public void FlipToEnemy() { }

	// RVA: 0xA1DF08 Offset: 0xA1DF08 VA: 0xA1DF08
	public float FollowEnemyRotZ(Transform itself) { }

	// RVA: 0xA1E18C Offset: 0xA1E18C VA: 0xA1E18C
	public void .ctor() { }
}

// Namespace: 
public enum SkillManager.SpecialSkill // TypeDefIndex: 8053
{
	// Fields
	public int value__; // 0x0
	public const SkillManager.SpecialSkill isForwardShot = 0;
	public const SkillManager.SpecialSkill isEnergyBall = 1;
	public const SkillManager.SpecialSkill isSelfDestroy = 2;
	public const SkillManager.SpecialSkill isFWA = 3;
	public const SkillManager.SpecialSkill isShield = 4;
	public const SkillManager.SpecialSkill isMultiFire = 5;
	public const SkillManager.SpecialSkill isKaioken = 6;
}

// Namespace: 
public enum SkillManager.AppearAtEnemySpot // TypeDefIndex: 8054
{
	// Fields
	public int value__; // 0x0
	public const SkillManager.AppearAtEnemySpot none = 0;
	public const SkillManager.AppearAtEnemySpot center = 1;
	public const SkillManager.AppearAtEnemySpot back = 2;
	public const SkillManager.AppearAtEnemySpot front = 3;
	public const SkillManager.AppearAtEnemySpot above = 4;
	public const SkillManager.AppearAtEnemySpot down = 5;
}

// Namespace: 
[CompilerGenerated]
private sealed class SkillManager.<TeleCo>d__86 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8055
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SkillManager <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA2126C Offset: 0xA2126C VA: 0xA2126C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA238B0 Offset: 0xA238B0 VA: 0xA238B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA238B4 Offset: 0xA238B4 VA: 0xA238B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA23C0C Offset: 0xA23C0C VA: 0xA23C0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA23C14 Offset: 0xA23C14 VA: 0xA23C14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA23C54 Offset: 0xA23C54 VA: 0xA23C54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SkillManager.<SuperTeleCo>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8056
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SkillManager <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA22634 Offset: 0xA22634 VA: 0xA22634
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA23C5C Offset: 0xA23C5C VA: 0xA23C5C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA23C60 Offset: 0xA23C60 VA: 0xA23C60 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA2404C Offset: 0xA2404C VA: 0xA2404C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA24054 Offset: 0xA24054 VA: 0xA24054 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA24094 Offset: 0xA24094 VA: 0xA24094 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SkillManager.<SetMoveSpeedForATime>d__113 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8057
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SkillManager <>4__this; // 0x20
	public Vector2 speedVec; // 0x28
	public float time; // 0x30
	private Vector2 <lastVec>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA23510 Offset: 0xA23510 VA: 0xA23510
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA2409C Offset: 0xA2409C VA: 0xA2409C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA240A0 Offset: 0xA240A0 VA: 0xA240A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA241A8 Offset: 0xA241A8 VA: 0xA241A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA241B0 Offset: 0xA241B0 VA: 0xA241B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA241F0 Offset: 0xA241F0 VA: 0xA241F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class SkillManager : MonoBehaviour // TypeDefIndex: 8058
{
	// Fields
	public int ki_skill_1; // 0x18
	public int ki_skill_2; // 0x1C
	public int ki_skill_3; // 0x20
	public int ki_kame; // 0x24
	public int ki_power_up; // 0x28
	public int ki_attack; // 0x2C
	public int ki_hurt; // 0x30
	[HideInInspector]
	public bool grounding; // 0x34
	[HideInInspector]
	public bool canDoubleJump; // 0x35
	[Header("Fireball")]
	public GameObject fireBall; // 0x38
	private float fireBallCounter; // 0x40
	private float fireBallCurrentBiggerRate; // 0x44
	public float fireBallMaxTime; // 0x48
	public float fireBallBiggerRateMax; // 0x4C
	public float fireballBiggerRate; // 0x50
	[Header("Kame")]
	public GameObject kameLine; // 0x58
	public GameObject bigKameLine; // 0x60
	public float kameDisableTime; // 0x68
	public GameObject specialSkillFx; // 0x70
	public GameObject specialSkillFx2; // 0x78
	[Header("Kaioken")]
	public float kaiokenDameRate; // 0x80
	public float kaiokenMoveRate; // 0x84
	public float kaiokenTime; // 0x88
	private float kaiokenCounter; // 0x8C
	public int kaiokenSfx; // 0x90
	[Header("SKill3")]
	public bool fwsFollowEnemy; // 0x94
	public float skill3MoveSpeed; // 0x98
	public GameObject forwardShotBall; // 0xA0
	public GameObject energyBall; // 0xA8
	public GameObject energyBallExtra; // 0xB0
	public GameObject shield; // 0xB8
	public float forwardAtkTime; // 0xC0
	public SkillManager.AppearAtEnemySpot skillSpawnSpot; // 0xC4
	public SkillManager.SpecialSkill skill3; // 0xC8
	public GameObject selfDestroyBall; // 0xD0
	[Header("Dash")]
	public float dashSpeed; // 0xD8
	public float dashTime; // 0xDC
	public bool isTele; // 0xE0
	public GameObject dashFx; // 0xE8
	public GameObject jumpFx; // 0xF0
	[Header("Tele")]
	public float teleDis; // 0xF8
	public float teleTime; // 0xFC
	[Header("UIUE")]
	public bool isUI; // 0x100
	public float UIRate; // 0x104
	[Header("After-Image")]
	public SpriteRenderer theSR; // 0x108
	public SpriteRenderer afterImage; // 0x110
	private Color afterImageColor; // 0x118
	public GameObject thunderAura; // 0x128
	public GameObject kaiokenAura; // 0x130
	private PlayerAttack playerAttack; // 0x138
	private PlayerMovement playerMovement; // 0x140
	private EnemyAI enemyAI; // 0x148
	public GameObject attackPoint; // 0x150
	public GameObject enemy; // 0x158
	private PlayerAnim anim; // 0x160
	private Rigidbody2D theRB; // 0x168
	private HealthManager healthManager; // 0x170
	private bool firstLoad; // 0x178
	public GameObject nextTransform; // 0x180
	private int startDamage; // 0x188
	private float startMoveSpeed; // 0x18C

	// Methods

	// RVA: 0xA1E194 Offset: 0xA1E194 VA: 0xA1E194
	public void ShowAfterImage() { }

	// RVA: 0xA1E410 Offset: 0xA1E410 VA: 0xA1E410
	public float FollowEnemyRotZByVector3(Vector3 transformCompareWithOriginEnemyTransform) { }

	// RVA: 0xA1E468 Offset: 0xA1E468 VA: 0xA1E468
	public float FollowSkillRotZByVector3(Vector3 transformCompareWithSkillPos, Transform skillTrans) { }

	// RVA: 0xA1E4BC Offset: 0xA1E4BC VA: 0xA1E4BC
	public void SetKnockBack(bool isPunch, Transform skillTrans) { }

	// RVA: 0xA1E7E8 Offset: 0xA1E7E8 VA: 0xA1E7E8
	public void Skill3_StartSet() { }

	// RVA: 0xA1E9B4 Offset: 0xA1E9B4 VA: 0xA1E9B4
	public void SetSpeedForATime(Vector2 speed, float time) { }

	// RVA: 0xA1EA7C Offset: 0xA1EA7C VA: 0xA1EA7C
	private void Start() { }

	// RVA: 0xA1ECF0 Offset: 0xA1ECF0 VA: 0xA1ECF0
	private void Update() { }

	// RVA: 0xA1E6E8 Offset: 0xA1E6E8 VA: 0xA1E6E8
	public void FlipToEnemy() { }

	// RVA: 0xA1F274 Offset: 0xA1F274 VA: 0xA1F274
	public void Release_Skill_MoveForward_Shot() { }

	// RVA: 0xA1F4FC Offset: 0xA1F4FC VA: 0xA1F4FC
	public float FollowEnemyRotZ(Transform attackpoint) { }

	// RVA: 0xA1F570 Offset: 0xA1F570 VA: 0xA1F570
	public void Release_Kame() { }

	// RVA: 0xA1F9BC Offset: 0xA1F9BC VA: 0xA1F9BC
	public void Release_Second_Kame() { }

	// RVA: 0xA1FCB4 Offset: 0xA1FCB4 VA: 0xA1FCB4
	public void ReleaseSkillContainer() { }

	// RVA: 0xA2020C Offset: 0xA2020C VA: 0xA2020C
	public void Release_Skill_EnergyBall() { }

	// RVA: 0xA2079C Offset: 0xA2079C VA: 0xA2079C
	public void Release_Skill_EnergyBall_WithRate30() { }

	// RVA: 0xA1B530 Offset: 0xA1B530 VA: 0xA1B530
	public int TotalKiPoint() { }

	// RVA: 0xA1B558 Offset: 0xA1B558 VA: 0xA1B558
	public int TotalDmgPoint() { }

	// RVA: 0xA207D0 Offset: 0xA207D0 VA: 0xA207D0
	public void Release_EnergyBall_Extra() { }

	// RVA: 0xA20C00 Offset: 0xA20C00 VA: 0xA20C00
	public void Combo() { }

	// RVA: 0xA20C1C Offset: 0xA20C1C VA: 0xA20C1C
	public void TransformSS() { }

	// RVA: 0xA20C20 Offset: 0xA20C20 VA: 0xA20C20
	public void Release_Skill_SelfDestroyBall() { }

	// RVA: 0xA20DC0 Offset: 0xA20DC0 VA: 0xA20DC0
	public void Release_Fireball() { }

	[IteratorStateMachine(typeof(SkillManager.<TeleCo>d__86))]
	// RVA: 0xA211F8 Offset: 0xA211F8 VA: 0xA211F8
	private IEnumerator TeleCo() { }

	// RVA: 0xA1E7B0 Offset: 0xA1E7B0 VA: 0xA1E7B0
	public void StopCor() { }

	// RVA: 0xA21308 Offset: 0xA21308 VA: 0xA21308
	public void Dash() { }

	// RVA: 0xA21388 Offset: 0xA21388 VA: 0xA21388
	public void IntsantiateDashFx() { }

	// RVA: 0xA21510 Offset: 0xA21510 VA: 0xA21510
	public void SuperTele() { }

	// RVA: 0xA21574 Offset: 0xA21574 VA: 0xA21574
	public void SuperTeleWithoutAnim() { }

	// RVA: 0xA21898 Offset: 0xA21898 VA: 0xA21898
	public void SuperTeleWithoutAnimWithRate(float rate) { }

	// RVA: 0xA21BD4 Offset: 0xA21BD4 VA: 0xA21BD4
	public void UltraTele() { }

	// RVA: 0xA21F08 Offset: 0xA21F08 VA: 0xA21F08
	public void TeleUpBack() { }

	// RVA: 0xA22290 Offset: 0xA22290 VA: 0xA22290
	public void TeleUpBackWithRate(float rate) { }

	[IteratorStateMachine(typeof(SkillManager.<SuperTeleCo>d__96))]
	// RVA: 0xA21294 Offset: 0xA21294 VA: 0xA21294
	private IEnumerator SuperTeleCo() { }

	// RVA: 0xA2265C Offset: 0xA2265C VA: 0xA2265C
	public void SSuperTele() { }

	// RVA: 0xA229C4 Offset: 0xA229C4 VA: 0xA229C4
	public void Jump() { }

	// RVA: 0xA22BCC Offset: 0xA22BCC VA: 0xA22BCC
	public void Skill3_Off() { }

	// RVA: 0xA22BE8 Offset: 0xA22BE8 VA: 0xA22BE8
	public void ResetATP() { }

	// RVA: 0xA22C44 Offset: 0xA22C44 VA: 0xA22C44
	public void Skill3() { }

	// RVA: 0xA231F0 Offset: 0xA231F0 VA: 0xA231F0
	public void KaiokenOn() { }

	// RVA: 0xA1F15C Offset: 0xA1F15C VA: 0xA1F15C
	public void KaiokenOff() { }

	// RVA: 0xA22FC8 Offset: 0xA22FC8 VA: 0xA22FC8
	public void FWAtk_Movement() { }

	// RVA: 0xA230DC Offset: 0xA230DC VA: 0xA230DC
	public void Shield() { }

	// RVA: 0xA22F68 Offset: 0xA22F68 VA: 0xA22F68
	public void Skill_MoveForward_Shot() { }

	// RVA: 0xA22F84 Offset: 0xA22F84 VA: 0xA22F84
	public void Skill_EnergyBall() { }

	// RVA: 0xA22FA0 Offset: 0xA22FA0 VA: 0xA22FA0
	public void Skill_SelfDestroy() { }

	// RVA: 0xA23444 Offset: 0xA23444 VA: 0xA23444
	public void Skill2() { }

	// RVA: 0xA234B4 Offset: 0xA234B4 VA: 0xA234B4
	public void MoveForward_Shot_Movement() { }

	// RVA: 0xA234B8 Offset: 0xA234B8 VA: 0xA234B8
	public void FWA_SetSpeed() { }

	// RVA: 0xA23410 Offset: 0xA23410 VA: 0xA23410
	public void SetSpeedZero() { }

	[IteratorStateMachine(typeof(SkillManager.<SetMoveSpeedForATime>d__113))]
	// RVA: 0xA1E9E4 Offset: 0xA1E9E4 VA: 0xA1E9E4
	private IEnumerator SetMoveSpeedForATime(float time, Vector2 speedVec) { }

	// RVA: 0xA23538 Offset: 0xA23538 VA: 0xA23538
	public void Kamehameha() { }

	// RVA: 0xA23728 Offset: 0xA23728 VA: 0xA23728
	public bool CanKame() { }

	// RVA: 0xA23750 Offset: 0xA23750 VA: 0xA23750
	public bool CanTele() { }

	// RVA: 0xA23778 Offset: 0xA23778 VA: 0xA23778
	public bool CanSkill2() { }

	// RVA: 0xA237A0 Offset: 0xA237A0 VA: 0xA237A0
	public bool CanSkill3() { }

	// RVA: 0xA237C8 Offset: 0xA237C8 VA: 0xA237C8
	public bool CanPU() { }

	// RVA: 0xA23830 Offset: 0xA23830 VA: 0xA23830
	public void SK_ShieldOn() { }

	// RVA: 0xA2388C Offset: 0xA2388C VA: 0xA2388C
	public void .ctor() { }
}

// Namespace: 
public class SkillShieldState : StateMachineBehaviour // TypeDefIndex: 8059
{
	// Methods

	// RVA: 0xA241F8 Offset: 0xA241F8 VA: 0xA241F8 Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA2432C Offset: 0xA2432C VA: 0xA2432C Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0xA2441C Offset: 0xA2441C VA: 0xA2441C
	public void .ctor() { }
}

// Namespace: 
public class SpeedAnimation : MonoBehaviour // TypeDefIndex: 8060
{
	// Fields
	public Animator anim; // 0x18
	public float speed; // 0x20

	// Methods

	// RVA: 0xA24424 Offset: 0xA24424 VA: 0xA24424
	private void Start() { }

	// RVA: 0xA24464 Offset: 0xA24464 VA: 0xA24464
	public void .ctor() { }
}

// Namespace: 
public class SplashScene : MonoBehaviour // TypeDefIndex: 8061
{
	// Fields
	public string sceneToLoad; // 0x18
	public bool isBackFace; // 0x20
	public GameObject gameScreen; // 0x28

	// Methods

	// RVA: 0xA2446C Offset: 0xA2446C VA: 0xA2446C
	private void Start() { }

	// RVA: 0xA24510 Offset: 0xA24510 VA: 0xA24510
	public void LoadMenu() { }

	// RVA: 0xA2456C Offset: 0xA2456C VA: 0xA2456C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class StartFight.<WaitToAppear>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8062
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StartFight <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA24A38 Offset: 0xA24A38 VA: 0xA24A38
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA24C94 Offset: 0xA24C94 VA: 0xA24C94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA24C98 Offset: 0xA24C98 VA: 0xA24C98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA24E00 Offset: 0xA24E00 VA: 0xA24E00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA24E08 Offset: 0xA24E08 VA: 0xA24E08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA24E48 Offset: 0xA24E48 VA: 0xA24E48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class StartFight.<WaitToPrepare>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 8063
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StartFight <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0xA24C64 Offset: 0xA24C64 VA: 0xA24C64
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0xA24E50 Offset: 0xA24E50 VA: 0xA24E50 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0xA24E54 Offset: 0xA24E54 VA: 0xA24E54 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0xA25058 Offset: 0xA25058 VA: 0xA25058 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0xA25060 Offset: 0xA25060 VA: 0xA25060 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0xA250A0 Offset: 0xA250A0 VA: 0xA250A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class StartFight : MonoBehaviour // TypeDefIndex: 8064
{
	// Fields
	public Transform playerStartPos; // 0x18
	public Transform enemyStartPos; // 0x20
	public static StartFight instance; // 0x0
	public GameObject player; // 0x28
	public GameObject enemy; // 0x30
	private float prepareTime; // 0x38
	public GameObject fightText; // 0x40
	public GameObject uiHide; // 0x48
	public float uiFloatTime; // 0x50
	public float fightTime; // 0x54
	public float waitToEndTime; // 0x58
	public bool isBiggerChar; // 0x5C
	public float biggerRate; // 0x60

	// Methods

	// RVA: 0xA24574 Offset: 0xA24574 VA: 0xA24574
	private void Awake() { }

	[IteratorStateMachine(typeof(StartFight.<WaitToAppear>d__14))]
	// RVA: 0xA249C4 Offset: 0xA249C4 VA: 0xA249C4
	private IEnumerator WaitToAppear() { }

	// RVA: 0xA24A60 Offset: 0xA24A60 VA: 0xA24A60
	private void Start() { }

	// RVA: 0xA24B74 Offset: 0xA24B74 VA: 0xA24B74
	public void EnableControl() { }

	// RVA: 0xA24BEC Offset: 0xA24BEC VA: 0xA24BEC
	public void DisableControl() { }

	[IteratorStateMachine(typeof(StartFight.<WaitToPrepare>d__18))]
	// RVA: 0xA24B00 Offset: 0xA24B00 VA: 0xA24B00
	private IEnumerator WaitToPrepare() { }

	// RVA: 0xA24C8C Offset: 0xA24C8C VA: 0xA24C8C
	public void .ctor() { }
}

// Namespace: 
public class StopAudioWhenExit : MonoBehaviour // TypeDefIndex: 8065
{
	// Methods

	// RVA: 0xA250A8 Offset: 0xA250A8 VA: 0xA250A8
	private void Start() { }

	// RVA: 0xA250AC Offset: 0xA250AC VA: 0xA250AC
	private void Update() { }

	// RVA: 0xA250B0 Offset: 0xA250B0 VA: 0xA250B0
	public void .ctor() { }
}

// Namespace: 
public class TagManager : MonoBehaviour // TypeDefIndex: 8066
{
	// Fields
	public string knockDownTag; // 0x18
	public string attackTag; // 0x20
	public string startTag; // 0x28
	public string shieldTag; // 0x30

	// Methods

	// RVA: 0xA250B8 Offset: 0xA250B8 VA: 0xA250B8
	public void SetKnockDown(GameObject target) { }

	// RVA: 0xA250DC Offset: 0xA250DC VA: 0xA250DC
	public void SetAttackPoint(GameObject target) { }

	// RVA: 0xA25100 Offset: 0xA25100 VA: 0xA25100
	public void SetShieldTag(GameObject target) { }

	// RVA: 0xA25124 Offset: 0xA25124 VA: 0xA25124
	public void .ctor() { }
}

// Namespace: 
public class Test : MonoBehaviour // TypeDefIndex: 8067
{
	// Fields
	public static Test instance; // 0x0
	public Transform targetTransform; // 0x18
	public float velocity; // 0x20
	public float curveHeight; // 0x24
	public bool isContainer; // 0x28
	public GameObject bullet; // 0x30
	public float elapsedTime; // 0x38
	public Rigidbody2D theRB; // 0x40
	private float deltaH; // 0x48
	private float totalTime; // 0x4C

	// Methods

	// RVA: 0xA251CC Offset: 0xA251CC VA: 0xA251CC
	private void Start() { }

	// RVA: 0xA25310 Offset: 0xA25310 VA: 0xA25310
	public float FollowEnemyRotZ() { }

	// RVA: 0xA25394 Offset: 0xA25394 VA: 0xA25394
	private void Update() { }

	// RVA: 0xA2546C Offset: 0xA2546C VA: 0xA2546C
	private void OnTriggerEnter2D(Collider2D collision) { }

	// RVA: 0xA25470 Offset: 0xA25470 VA: 0xA25470
	public void .ctor() { }
}

// Namespace: 
public class Timer : MonoBehaviour // TypeDefIndex: 8068
{
	// Fields
	private bool claimed; // 0x18
	public bool canReward; // 0x19

	// Methods

	// RVA: 0xA25478 Offset: 0xA25478 VA: 0xA25478
	public void Check() { }

	// RVA: 0xA25624 Offset: 0xA25624 VA: 0xA25624
	public void Claim() { }

	// RVA: 0xA25678 Offset: 0xA25678 VA: 0xA25678
	public void ResetDaily() { }

	// RVA: 0xA2567C Offset: 0xA2567C VA: 0xA2567C
	public void .ctor() { }
}

// Namespace: 
public class Tips : MonoBehaviour // TypeDefIndex: 8069
{
	// Fields
	public GameObject[] tips; // 0x18
	private int currentTips; // 0x20

	// Methods

	// RVA: 0xA25684 Offset: 0xA25684 VA: 0xA25684
	private void Start() { }

	// RVA: 0xA257D4 Offset: 0xA257D4 VA: 0xA257D4
	public void Click() { }

	// RVA: 0xA258F4 Offset: 0xA258F4 VA: 0xA258F4
	public void .ctor() { }
}

// Namespace: 
public class Tournament : MonoBehaviour // TypeDefIndex: 8070
{
	// Fields
	private int[] allCharsIndex; // 0x18
	private int[] allCharsIndexExcept; // 0x20
	public GameObject[] allChars; // 0x28
	public GameObject player; // 0x30
	public int[] fighters1; // 0x38
	public int[] fighters2; // 0x40
	public int[] fighters3; // 0x48
	public int winner; // 0x50
	public Image[] avts1; // 0x58
	public Image[] avts2; // 0x60
	public Image[] avts3; // 0x68
	public Image winnerImg; // 0x70
	public GameObject startBtn; // 0x78
	public GameObject fightBtn; // 0x80
	public GameObject declareBtn; // 0x88
	public GameObject selectFighterTable; // 0x90

	// Methods

	// RVA: 0xA258FC Offset: 0xA258FC VA: 0xA258FC
	public void DeclareTour() { }

	// RVA: 0xA26018 Offset: 0xA26018 VA: 0xA26018
	public void LoadTour() { }

	// RVA: 0xA2645C Offset: 0xA2645C VA: 0xA2645C
	public void ResetTour() { }

	// RVA: 0xA266DC Offset: 0xA266DC VA: 0xA266DC
	public void Fight() { }

	// RVA: 0xA269C4 Offset: 0xA269C4 VA: 0xA269C4
	public void LoadFighter() { }

	// RVA: 0xA26A80 Offset: 0xA26A80 VA: 0xA26A80
	public void StartFunc() { }

	// RVA: 0xA26624 Offset: 0xA26624 VA: 0xA26624
	public void StartCheckFunc() { }

	// RVA: 0xA26B4C Offset: 0xA26B4C VA: 0xA26B4C
	public void TourSelectFighter() { }

	// RVA: 0xA26D28 Offset: 0xA26D28 VA: 0xA26D28
	public void ResetScene() { }

	// RVA: 0xA26DEC Offset: 0xA26DEC VA: 0xA26DEC
	public void .ctor() { }
}

// Namespace: 
public class UIController : MonoBehaviour // TypeDefIndex: 8071
{
	// Fields
	private GameObject enemy; // 0x18
	private GameObject player; // 0x20
	public HealthManager enemyHM; // 0x28
	public HealthManager playerHM; // 0x30
	public Slider enemyHpSlide; // 0x38
	public Slider playerHpSlide; // 0x40
	public Slider enemyKiSlide; // 0x48
	public Slider playerKiSlide; // 0x50
	public Slider EHS; // 0x58
	public Slider PHS; // 0x60
	public Slider playerTKiSlider; // 0x68
	public Slider enemyTKiSlider; // 0x70
	public Slider pFullKiSlider; // 0x78
	public Slider eFullKiSlider; // 0x80
	public Joystick joystick; // 0x88
	public PowerUpButton powerUpBtn; // 0x90
	public static UIController instance; // 0x0
	private float checkTime; // 0x98
	private float pCheckCounter; // 0x9C
	private float eCheckCounter; // 0xA0
	private float eLastHP; // 0xA4
	private float pLastHP; // 0xA8
	public GameObject UI; // 0xB0
	public GameObject pauseTable; // 0xB8
	public GameObject volume; // 0xC0
	public GameObject navigation; // 0xC8
	public GameObject koDialog; // 0xD0
	public GameObject aiButton; // 0xD8
	public Image playerAvt; // 0xE0
	public Image enemyAvt; // 0xE8
	public GameObject endTable; // 0xF0
	public GameObject claimX2Btn; // 0xF8
	public TextMeshProUGUI endText; // 0x100
	public TextMeshProUGUI coinText; // 0x108
	public TextMeshProUGUI dbText; // 0x110
	public TextMeshProUGUI sfxText; // 0x118
	private PlayerMovement playerMovement; // 0x120
	private PlayerAttack playerAttack; // 0x128
	public Image[] pP; // 0x130
	public Image[] eP; // 0x138
	[HideInInspector]
	public int playerTourStopPoint; // 0x140
	private SkillManager pSKM; // 0x148
	public Button btn_skill3; // 0x150
	public Button btn_skill2; // 0x158
	public Button btn_jump; // 0x160
	public GameObject skill3_btn_img; // 0x168
	public GameObject skill2_btn_img; // 0x170
	public GameObject kame_btn_img; // 0x178
	public GameObject tele_btn_img; // 0x180
	public GameObject dash_btn_img; // 0x188
	public GameObject jump_btn_img; // 0x190
	public Animator pTransformBarAnim; // 0x198
	public Animator eTransformBarAnim; // 0x1A0
	public Slider transformSlider; // 0x1A8
	public Slider eTransformSlider; // 0x1B0
	public GameObject transformMask; // 0x1B8
	public GameObject eTransformMask; // 0x1C0

	// Methods

	// RVA: 0xA26E88 Offset: 0xA26E88 VA: 0xA26E88
	private void Awake() { }

	// RVA: 0xA26EE0 Offset: 0xA26EE0 VA: 0xA26EE0
	public GameObject GetPlayer() { }

	// RVA: 0xA26EE8 Offset: 0xA26EE8 VA: 0xA26EE8
	public GameObject GetEnemy() { }

	// RVA: 0xA26EF0 Offset: 0xA26EF0 VA: 0xA26EF0
	public void SetNaviOff() { }

	// RVA: 0xA26F10 Offset: 0xA26F10 VA: 0xA26F10
	public void NaviHideShow() { }

	// RVA: 0xA26F9C Offset: 0xA26F9C VA: 0xA26F9C
	private void Start() { }

	// RVA: 0xA2734C Offset: 0xA2734C VA: 0xA2734C
	public void SetQuickPoint() { }

	// RVA: 0xA26FD4 Offset: 0xA26FD4 VA: 0xA26FD4
	private void StartFunc() { }

	// RVA: 0xA275B4 Offset: 0xA275B4 VA: 0xA275B4
	public void SetEnemyAI() { }

	// RVA: 0xA27510 Offset: 0xA27510 VA: 0xA27510
	public void CheckSFX() { }

	// RVA: 0xA27610 Offset: 0xA27610 VA: 0xA27610
	private void Update() { }

	// RVA: 0xA289C4 Offset: 0xA289C4 VA: 0xA289C4
	public void Attack() { }

	// RVA: 0xA289E0 Offset: 0xA289E0 VA: 0xA289E0
	public void Skill0() { }

	// RVA: 0xA28A18 Offset: 0xA28A18 VA: 0xA28A18
	public void Skill2() { }

	// RVA: 0xA28A8C Offset: 0xA28A8C VA: 0xA28A8C
	public void Skill3() { }

	// RVA: 0xA28AE4 Offset: 0xA28AE4 VA: 0xA28AE4
	public void PowerOff() { }

	// RVA: 0xA28B00 Offset: 0xA28B00 VA: 0xA28B00
	public void Jump() { }

	// RVA: 0xA28B58 Offset: 0xA28B58 VA: 0xA28B58
	public void Reload() { }

	// RVA: 0xA28C08 Offset: 0xA28C08 VA: 0xA28C08
	public void LoadScene() { }

	// RVA: 0xA28018 Offset: 0xA28018 VA: 0xA28018
	public void Transform() { }

	// RVA: 0xA284D0 Offset: 0xA284D0 VA: 0xA284D0
	public void ETransform() { }

	// RVA: 0xA28C5C Offset: 0xA28C5C VA: 0xA28C5C
	public void End() { }

	// RVA: 0xA291DC Offset: 0xA291DC VA: 0xA291DC
	public void MuteUnmute() { }

	// RVA: 0xA29258 Offset: 0xA29258 VA: 0xA29258
	public void ClaimX2() { }

	// RVA: 0xA29530 Offset: 0xA29530 VA: 0xA29530
	public void .ctor() { }
}

// Namespace: 
public class UIElement : MonoBehaviour // TypeDefIndex: 8072
{
	// Fields
	public Sprite avatar; // 0x18
	public Sprite preview; // 0x20
	public int price; // 0x28
	public int specialFxPoint; // 0x2C
	public bool openAtStart; // 0x30

	// Methods

	// RVA: 0xA295B8 Offset: 0xA295B8 VA: 0xA295B8
	public void .ctor() { }
}

// Namespace: 
public class UpAndDown : MonoBehaviour // TypeDefIndex: 8073
{
	// Fields
	public float deltaHeight; // 0x18
	public float velocity; // 0x1C
	private Vector2 startPos; // 0x20
	private bool uping; // 0x28
	private Vector2 v; // 0x2C

	// Methods

	// RVA: 0xA295C0 Offset: 0xA295C0 VA: 0xA295C0
	private void Start() { }

	// RVA: 0xA295EC Offset: 0xA295EC VA: 0xA295EC
	private void Update() { }

	// RVA: 0xA296D8 Offset: 0xA296D8 VA: 0xA296D8
	public void .ctor() { }
}
