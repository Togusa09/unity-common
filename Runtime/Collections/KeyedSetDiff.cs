using System;
using System.Collections.Generic;

namespace Anarksoft.SharedCore.Collections
{
    /// <summary>
    /// Generic keyed-collection reconciliation and set-diffing utilities.
    /// </summary>
    public static class KeyedSetDiff
    {
        /// <summary>
        /// Reconciles <paramref name="active"/> against <paramref name="desired"/>:
        /// removes stale keys via <paramref name="onRemove"/>, updates existing keys via <paramref name="onUpdate"/>,
        /// and adds new keys via <paramref name="onAdd"/>.
        /// </summary>
        public static void Sync<TKey, TActive, TDesired>(
            IDictionary<TKey, TActive> active,
            IReadOnlyDictionary<TKey, TDesired> desired,
            Func<TKey, TDesired, TActive> onAdd,
            Action<TKey, TActive, TDesired> onUpdate,
            Action<TKey, TActive> onRemove)
        {
            if (active == null)
            {
                throw new ArgumentNullException(nameof(active));
            }

            if (desired == null)
            {
                throw new ArgumentNullException(nameof(desired));
            }

            // 1. Collect and remove stale keys without mutating active during enumeration.
            List<TKey> toRemove = null;
            foreach (KeyValuePair<TKey, TActive> kvp in active)
            {
                if (!desired.ContainsKey(kvp.Key))
                {
                    toRemove ??= new List<TKey>();
                    toRemove.Add(kvp.Key);
                }
            }

            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    TKey key = toRemove[i];
                    TActive value = active[key];
                    active.Remove(key);
                    onRemove?.Invoke(key, value);
                }
            }

            // 2. Update existing keys and add newly desired keys.
            foreach (KeyValuePair<TKey, TDesired> kvp in desired)
            {
                if (active.TryGetValue(kvp.Key, out TActive existing))
                {
                    onUpdate?.Invoke(kvp.Key, existing, kvp.Value);
                }
                else if (onAdd != null)
                {
                    active[kvp.Key] = onAdd(kvp.Key, kvp.Value);
                }
            }
        }

        /// <summary>
        /// Computes added and removed keys between <paramref name="current"/> and <paramref name="desired"/>.
        /// </summary>
        public static void Diff<TKey>(
            IEnumerable<TKey> current,
            IEnumerable<TKey> desired,
            ICollection<TKey> added,
            ICollection<TKey> removed,
            IEqualityComparer<TKey> comparer = null)
        {
            var currentSet = current != null ? new HashSet<TKey>(current, comparer) : new HashSet<TKey>(comparer);
            var desiredSet = desired != null ? new HashSet<TKey>(desired, comparer) : new HashSet<TKey>(comparer);

            if (removed != null)
            {
                foreach (TKey key in currentSet)
                {
                    if (!desiredSet.Contains(key))
                    {
                        removed.Add(key);
                    }
                }
            }

            if (added != null)
            {
                foreach (TKey key in desiredSet)
                {
                    if (!currentSet.Contains(key))
                    {
                        added.Add(key);
                    }
                }
            }
        }
    }
}
