using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HuynnLib
{
    public class LazyPooling : MonoBehaviour
    {
        private static LazyPooling _instant;
        public static LazyPooling Instant
        {
            get
            {
                if (_instant == null)
                {
                    if (FindObjectOfType<LazyPooling>() != null)
                        _instant = FindObjectOfType<LazyPooling>();
                    else
                    {
                        GameObject go = new GameObject("Singleton_" + typeof(LazyPooling).Name);
                        _instant = go.AddComponent<LazyPooling>();
                    }
                }

                return _instant;
            }
        }

        void Awake()
        {
            if (_instant != null && _instant.gameObject.GetInstanceID() != this.gameObject.GetInstanceID())
            {
                Debug.LogError("Singleton already exist " + _instant.gameObject.name);
                Destroy(this.gameObject);
            }
            else
                _instant = this.GetComponent<LazyPooling>();
        }

        Dictionary<GameObject, List<GameObject>> _poolObjects2 = new();

        public GameObject GetObj(GameObject objKey, bool isKeepParent = false)
        {
            if (!_poolObjects2.ContainsKey(objKey))
            {
                _poolObjects2.Add(objKey, new List<GameObject>());
            }
            foreach (var g in _poolObjects2[objKey])
            {
                if (g == null || g.gameObject.activeSelf) continue;
                return g;
            }
            GameObject g2 = Instantiate(objKey);
            _poolObjects2[objKey].Add(g2);
            if (isKeepParent)
                g2.transform.SetParent(objKey.transform.parent);
            return g2;
        }

        public GameObject GetObj(GameObject objKey, float lifeTime, bool isKeepParent = false)
        {
            GameObject obj = GetObj(objKey, isKeepParent);

            obj.gameObject.SetActive(true);

            StartCoroutine(AutoReset(obj,lifeTime));

            return obj;
        }

        private IEnumerator AutoReset(GameObject obj,float time)
        {
            yield return new WaitForSeconds(time);

            if (obj != null && obj.gameObject.activeSelf)
            {
                obj.gameObject.SetActive(false);
            }
        }

        Dictionary<Component, List<Component>> _poolObjt = new Dictionary<Component, List<Component>>();

        public T getObj<T>(T objKey, bool isKeepParent = false) where T : Component
        {
            if (objKey == null)
            {
                Debug.LogError("getObj: objKey is NULL");
                return null;
            }

            if (!_poolObjt.TryGetValue(objKey, out var list))
            {
                list = new List<Component>();
                _poolObjt.Add(objKey, list);
            }

            for (int i = list.Count - 1; i >= 0; i--)
            {
                T g = list[i] as T;

                if (g == null)
                {
                    list.RemoveAt(i);
                    continue;
                }

                if (!g.gameObject.activeSelf)
                {
                    return g;
                }
            }

            T g2 = Instantiate(objKey);

            if (g2 == null)
            {
                Debug.LogError("getObj: Instantiate failed");
                return null;
            }

            if (isKeepParent && objKey.transform.parent != null)
                g2.transform.SetParent(objKey.transform.parent);

            list.Add(g2);
            return g2;
        }


        public T getObj<T>(T objKey, float lifeTime, bool isKeepParent = false) where T : Component
        {
            T obj = getObj(objKey, isKeepParent);

            obj.gameObject.SetActive(true);

            StartCoroutine(AutoReset(objKey, obj, lifeTime));

            return obj;
        }


        public void resetObj<T>(T objKey) where T : Component
        {
            if (!_poolObjt.ContainsKey(objKey))
            {
                return;
            }

            foreach (T g in _poolObjt[objKey])
            {
                g.gameObject.SetActive(false);
            }
        }

        private IEnumerator AutoReset<T>(T objKey, T obj, float time) where T : Component
        {
            yield return new WaitForSeconds(time);

            if (obj != null && obj.gameObject.activeSelf)
            {
                obj.gameObject.SetActive(false);
            }
        }

        public void CreatePool<T>(T keyObj, int size) where T : Component
        {
            if (!_poolObjt.ContainsKey(keyObj))
            {
                _poolObjt.Add(keyObj, new List<Component>());
            }
            for (int i = 0; i < size; i++)
            {
                this.getObj<T>(keyObj, true).gameObject.SetActive(false);
            }
        }
    }
}
