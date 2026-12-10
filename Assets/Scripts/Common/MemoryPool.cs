using System.Collections.Generic;
using UnityEngine;

public class MemoryPool<T> where T : Component
{
    private class PoolItem
    {
        public GameObject gameObject;
        public T component;
        private bool isActive;

        public bool IsActive
        {
            set
            {
                isActive = value;
                gameObject.SetActive(isActive);
            }
            get => isActive;
        }
    }
    private GameObject poolObject;
    private List<PoolItem> poolItemList;

    // 오브젝트 부족할 때 Instantiate()로 추가할 오브젝트 개수
    private readonly int increaseCount = 5;

    public int MaxCount { private set; get; } // 리스트에 등록된 오브젝트 개수
    public int ActiveCount { private set; get; } // 활성화 중인 오브젝트 개수

    private Vector3 tempPosition = new Vector3(0, 0, -10);

    public MemoryPool(GameObject poolObject)
    {
        MaxCount = 0;
        ActiveCount = 0;
        this.poolObject = poolObject;

        poolItemList = new List<PoolItem>();
    }

    /// <summary>
    /// increaseCount 단위로 오브젝트 생성
    /// </summary>
    public void InstantiateObjects(Transform parent)
    {
        MaxCount += increaseCount;

        for (int i = 0; i < increaseCount; i++)
        {
            GameObject clone = GameObject.Instantiate(poolObject, parent);
            clone.transform.position = tempPosition;

            PoolItem poolItem = new PoolItem()
            {
                gameObject = clone,
                component = clone.gameObject.GetComponent<T>(),
                IsActive = false
            };

            poolItemList.Add(poolItem);
        }
    }

    /// <summary>
    /// 현재 관리 중인 모든 오브젝트 제거
    /// </summary>
    public void DestroyObjects()
    {
        if (poolItemList == null) return;

        int count = poolItemList.Count;
        for(int i = 0;i < count; i++)
        {
            GameObject.Destroy(poolItemList[i].gameObject);
        }

        poolItemList.Clear();
        MaxCount = 0;
        ActiveCount = 0;
    }

    /// <summary>
    /// poolItemList에 저장된 오브젝트 활성화해서 재사용.
    /// 모든 오브젝트가 사용 중인 경우 추가 생성.
    /// </summary>
    public GameObject ActivatePoolItem(Vector3 position, Transform parent = null)
    {
        if (poolItemList == null) return null;

        if(TryGetPoolItem(position, parent, out PoolItem poolItem))
        {
            return poolItem.gameObject;
        }

        return null;
    }

    public T ActivatePoolItemComponent(Vector3 position, Transform parent = null)
    {
        if (poolItemList == null) return null;

        if (TryGetPoolItem(position, parent, out PoolItem poolItem))
        {
            return poolItem.component;
        }

        return null;
    }

    private bool TryGetPoolItem(Vector3 position, Transform parent, out PoolItem poolItem)
    {
        // 생성해둔 오브젝트 수와 활성화된 오브젝트 수 비교해서 같다면 추가로 생성
        if (MaxCount == ActiveCount)
        {
            InstantiateObjects(parent);
        }

        int count = poolItemList.Count;
        for (int i = 0; i < count; i++)
        {
            poolItem = poolItemList[i];

            if (poolItem.IsActive == false)
            {
                ActiveCount++;

                poolItem.gameObject.transform.position = position;
                poolItem.IsActive = true;

                return true;
            }
        }

        poolItem = null;
        return false;
    }

    public void DeactivatePoolItem(GameObject removeObject)
    {
        if (poolItemList == null || removeObject == null) return;

        int count = poolItemList.Count;
        for (int i = 0; i < count; i++)
        {
            PoolItem poolItem = poolItemList[i];

            if(poolItem.gameObject == removeObject)
            {
                ActiveCount--;

                poolItem.IsActive = false;
                poolItem.gameObject.transform.position = tempPosition;

                return;
            }
        }
    }

    public void DeactivateAllPoolItems()
    {
        if (poolItemList == null || poolItemList.Count == 0) return;

        foreach( PoolItem poolItem in poolItemList)
        {
            if(poolItem.gameObject != null && poolItem.IsActive)
            {
                poolItem.IsActive = false;
                poolItem.gameObject.transform.position = tempPosition;
            }
        }
        ActiveCount = 0;
    }
}
