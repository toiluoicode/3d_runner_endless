using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChunkManager : MonoBehaviour
{
    public static ChunkManager Instance { get; private set; }
    private Queue<GameObject> objPoolQueue = new Queue<GameObject>();
    [SerializeField] private List<GameObject> prefabsList;
    [SerializeField] private int poolSize;
    private int indexPrefabsList = 0;
    private int nextChunk = 4;
    private GameObject lastChunk;
    private GameObject player;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    void Start()
    {
        player = GameObject.FindWithTag("Player");

        InitPooling();
        SqawnChunkStart();
    }
    void Update()
    {
        SqawnTile();
    }
    public void InitPooling()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject gameObject = Instantiate(prefabsList[indexPrefabsList], transform);
            gameObject.SetActive(false);
            objPoolQueue.Enqueue(gameObject);
            if (indexPrefabsList == 2)
            {
                indexPrefabsList = 0;
            }
            else
            {
                indexPrefabsList++;
            }
        }
    }
    public GameObject GetPoolingObject()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject chunk = objPoolQueue.Dequeue();
            
            objPoolQueue.Enqueue(chunk);
            if (!chunk.activeInHierarchy)
            {
                return chunk;
            }
        }
        return null;
    }
    public void SqawnChunkStart()
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject chunk = GetPoolingObject();
            chunk.SetActive(true);
            chunk.transform.position = new Vector3(0, 0.5f, nextChunk);
            lastChunk = chunk;
            nextChunk += 10;
        }
    }
     void SqawnTile()
    {
        if ((lastChunk.transform.position.z - player.transform.position.z) < 50)
        {
            GameObject chunk = GetPoolingObject();
            chunk.SetActive(true);
            chunk.transform.position = new Vector3(0, 0.5f, lastChunk.transform.position.z+10);
            lastChunk = chunk;

        }
    }
    
}
