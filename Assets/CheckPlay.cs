using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Video;

public class CheckPlay : MonoBehaviour
{
    // 바꾸기.
    public AudioSource source;
    public Light light;
    private bool isColorPlay = false;
    public NPCMove[] npcMoves;
    bool isGameOver = false;

    public Volume _volume;
    Bloom _bloom;
    Tonemapping _tonemapping;
    
    public float rotateSpeed = 200f;
    float yRotation;
    
    public Renderer[] _renderers;
    [SerializeField]
    float moveSpeed = 5f;

    [SerializeField] private VideoPlayer _player;
    MeshRenderer _videoPlayerRenderer;
    
    private void Awake()
    {
        light.color = Color.white;
        if (_volume.profile.TryGet(out _tonemapping))
        {
            _tonemapping.mode.value = TonemappingMode.Neutral;
        }
        if (_volume.profile.TryGet(out _bloom))
        {
            _bloom.intensity.value = 0f;
        }
        _videoPlayerRenderer = _player.GetComponent<MeshRenderer>();
        _videoPlayerRenderer.enabled = false;
    }

    void Start()
    {
        StartCoroutine("ColorChange");
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Door"))
        {
            source.Play();
            isColorPlay = true;
            foreach (NPCMove move in npcMoves)
            {
                move.isAnimating = true;
            }

            if (_volume.profile.TryGet(out _tonemapping))
            {
                _tonemapping.mode.value = TonemappingMode.ACES;
            }

            if (_volume.profile.TryGet(out _bloom))
            {
                _bloom.intensity.value = 1.5f;
            }
            _player.Play();
            _videoPlayerRenderer = _player.GetComponent<MeshRenderer>();
            _videoPlayerRenderer.enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Door"))
        {
            source.Pause();
            isColorPlay = false;
            light.color = Color.white;
            light.intensity = 5f;
            foreach (NPCMove move in npcMoves)
            {
                move.isAnimating = false;
            }
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].material.EnableKeyword("_EMISSION");
                _renderers[i].material.SetColor("_EmissionColor", Color.white);
            }
            if (_volume.profile.TryGet(out _tonemapping))
            {
                _tonemapping.mode.value = TonemappingMode.Neutral;
            }

            if (_volume.profile.TryGet(out _bloom))
            {
                _bloom.intensity.value = 0f;
            }
            _player.Pause();
            _videoPlayerRenderer = _player.GetComponent<MeshRenderer>();
            _videoPlayerRenderer.enabled = false;
        }
    }

    private Color stoneColor; 

    IEnumerator ColorChange()
    {
        while (!isGameOver)
        {
            if (isColorPlay)
            {
                light.color = Random.ColorHSV();
                light.intensity = Random.Range(5f, 10f);
                for (int i = 0; i < _renderers.Length; i++)
                {
                    Material mat = _renderers[i].material;
                    stoneColor= Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f) * 5f;
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", stoneColor);
                }
                yield return new WaitForSeconds(0.1f);
            }
            else if (!isColorPlay)
            {
                yield return null;
            }
        }
    }
    
    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.Self);
        
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            yRotation += mouseX * rotateSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
        }
    }
}