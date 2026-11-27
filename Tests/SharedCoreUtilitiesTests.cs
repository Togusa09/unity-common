using System.Collections.Generic;
using Anarksoft.SharedCore.Collections;
using Anarksoft.SharedCore.Graphs;
using Anarksoft.SharedCore.Pooling;
using NUnit.Framework;
using UnityEngine;

namespace Anarksoft.SharedCore.Tests
{
    public class SharedCoreUtilitiesTests
    {
        private class DummyComponent : MonoBehaviour
        {
            public bool WasReset;
            public bool WasActivated;
        }

        private class DummyPool : ComponentPool<DummyComponent>
        {
            public DummyComponent Acquire() => AcquireInstance();

            protected override void OnBeforeActivate(DummyComponent item)
            {
                item.WasActivated = true;
            }

            protected override void OnResetAndDeactivate(DummyComponent item)
            {
                item.WasReset = true;
            }
        }

        [Test]
        public void GraphTraversal_BreadthFirstSearch_HandlesCyclesAndBranches()
        {
            var graph = new Dictionary<string, string[]>
            {
                ["A"] = new[] { "B", "C" },
                ["B"] = new[] { "A", "D" },
                ["C"] = new[] { "D" },
                ["D"] = new[] { "B" },
            };

            var visited = new List<string>();
            GraphTraversal.BreadthFirstSearch(
                "A",
                node => graph.TryGetValue(node, out var neighbors) ? neighbors : null,
                node => visited.Add(node));

            CollectionAssert.AreEqual(new[] { "A", "B", "C", "D" }, visited);
        }

        [Test]
        public void GraphTraversal_MultiSource_VisitsAllComponentsOnce()
        {
            var graph = new Dictionary<string, string[]>
            {
                ["A"] = new[] { "B" },
                ["B"] = new[] { "A" },
                ["X"] = new[] { "Y" },
            };

            var visited = new List<string>();
            GraphTraversal.BreadthFirstSearch(
                new[] { "A", "X" },
                node => graph.TryGetValue(node, out var neighbors) ? neighbors : null,
                node => visited.Add(node));

            Assert.AreEqual(4, visited.Count);
            CollectionAssert.AreEquivalent(new[] { "A", "B", "X", "Y" }, visited);
        }

        [Test]
        public void KeyedSetDiff_Sync_AddsUpdatesAndRemovesSafely()
        {
            var active = new Dictionary<string, int>
            {
                ["keep"] = 1,
                ["stale"] = 2,
            };

            var desired = new Dictionary<string, int>
            {
                ["keep"] = 10,
                ["added"] = 30,
            };

            var removed = new List<string>();
            var updated = new List<string>();
            var added = new List<string>();

            KeyedSetDiff.Sync(
                active,
                desired,
                onAdd: (key, val) => { added.Add(key); return val; },
                onUpdate: (key, cur, next) => { updated.Add(key); active[key] = next; },
                onRemove: (key, cur) => removed.Add(key));

            CollectionAssert.AreEqual(new[] { "stale" }, removed);
            CollectionAssert.AreEqual(new[] { "keep" }, updated);
            CollectionAssert.AreEqual(new[] { "added" }, added);
            Assert.AreEqual(2, active.Count);
            Assert.AreEqual(10, active["keep"]);
            Assert.AreEqual(30, active["added"]);
        }

        [Test]
        public void ComponentPool_AcquireAndRelease_ReusesPooledInstances()
        {
            var poolGo = new GameObject("DummyPool");
            var pool = poolGo.AddComponent<DummyPool>();

            DummyComponent first = pool.Acquire();
            Assert.IsNotNull(first);
            Assert.IsTrue(first.WasActivated);
            Assert.IsTrue(first.gameObject.activeSelf);
            Assert.AreEqual(0, pool.AvailableCount);

            pool.Release(first);
            Assert.IsTrue(first.WasReset);
            Assert.IsFalse(first.gameObject.activeSelf);
            Assert.AreEqual(poolGo.transform, first.transform.parent);
            Assert.AreEqual(1, pool.AvailableCount);

            DummyComponent reused = pool.Acquire();
            Assert.AreSame(first, reused);
            Assert.AreEqual(0, pool.AvailableCount);

            Object.DestroyImmediate(reused.gameObject);
            Object.DestroyImmediate(poolGo);
        }
    }
}
