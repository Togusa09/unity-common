using System.Collections.Generic;
using UnityEngine;

namespace Anarksoft.SharedCore.Pooling
{
    /// <summary>
    /// Generic MonoBehaviour pool for Unity Component instances.
    /// </summary>
    public abstract class ComponentPool<T> : MonoBehaviour where T : Component
    {
        private readonly Stack<T> _available = new Stack<T>();

        public int AvailableCount => _available.Count;

        /// <summary>
        /// Acquires an instance from the pool or creates a new one, detaches it, and activates its GameObject.
        /// </summary>
        protected T AcquireInstance()
        {
            T item = null;
            while (_available.Count > 0 && item == null)
            {
                item = _available.Pop();
            }

            if (item == null)
            {
                item = CreateInstance();
            }

            if (item == null)
            {
                return null;
            }

            OnBeforeActivate(item);
            item.transform.SetParent(null);
            item.gameObject.SetActive(true);
            return item;
        }

        /// <summary>
        /// Resets, deactivates, reparents, and returns an instance to the pool.
        /// </summary>
        public virtual void Release(T item)
        {
            if (item == null)
            {
                return;
            }

            OnResetAndDeactivate(item);
            item.gameObject.SetActive(false);
            item.transform.SetParent(transform);
            _available.Push(item);
        }

        /// <summary>
        /// Destroys all currently pooled inactive instances.
        /// </summary>
        public void ClearPool()
        {
            while (_available.Count > 0)
            {
                T item = _available.Pop();
                if (item != null)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(item.gameObject);
                    }
                    else
                    {
                        DestroyImmediate(item.gameObject);
                    }
                }
            }
        }

        /// <summary>
        /// Creates a new inactive component instance when the pool is empty.
        /// </summary>
        protected virtual T CreateInstance()
        {
            var go = new GameObject(typeof(T).Name);
            go.SetActive(false);
            return go.AddComponent<T>();
        }

        /// <summary>
        /// Hook invoked before an acquired instance is activated.
        /// </summary>
        protected virtual void OnBeforeActivate(T item) { }

        /// <summary>
        /// Hook invoked before a released instance is deactivated and returned to the pool.
        /// </summary>
        protected virtual void OnResetAndDeactivate(T item) { }
    }
}
