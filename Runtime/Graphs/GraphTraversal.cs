using System;
using System.Collections.Generic;

namespace Anarksoft.SharedCore.Graphs
{
    /// <summary>
    /// Generic, cycle-safe breadth-first graph traversal utilities.
    /// </summary>
    public static class GraphTraversal
    {
        public static void BreadthFirstSearch<TNode>(
            TNode start,
            Func<TNode, IEnumerable<TNode>> getNeighbors,
            Action<TNode> onVisit,
            IEqualityComparer<TNode> comparer = null)
        {
            if (start == null || getNeighbors == null || onVisit == null)
            {
                return;
            }

            var visited = new HashSet<TNode>(comparer);
            var queue = new Queue<TNode>();

            visited.Add(start);
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                TNode current = queue.Dequeue();
                onVisit(current);

                IEnumerable<TNode> neighbors = getNeighbors(current);
                if (neighbors == null)
                {
                    continue;
                }

                foreach (TNode neighbor in neighbors)
                {
                    if (neighbor == null || !visited.Add(neighbor))
                    {
                        continue;
                    }

                    queue.Enqueue(neighbor);
                }
            }
        }

        public static void BreadthFirstSearch<TNode>(
            IEnumerable<TNode> starts,
            Func<TNode, IEnumerable<TNode>> getNeighbors,
            Action<TNode> onVisit,
            IEqualityComparer<TNode> comparer = null)
        {
            if (starts == null || getNeighbors == null || onVisit == null)
            {
                return;
            }

            var visited = new HashSet<TNode>(comparer);
            var queue = new Queue<TNode>();

            foreach (TNode start in starts)
            {
                if (start != null && visited.Add(start))
                {
                    queue.Enqueue(start);
                }
            }

            while (queue.Count > 0)
            {
                TNode current = queue.Dequeue();
                onVisit(current);

                IEnumerable<TNode> neighbors = getNeighbors(current);
                if (neighbors == null)
                {
                    continue;
                }

                foreach (TNode neighbor in neighbors)
                {
                    if (neighbor == null || !visited.Add(neighbor))
                    {
                        continue;
                    }

                    queue.Enqueue(neighbor);
                }
            }
        }

        public static HashSet<TNode> CollectReachable<TNode>(
            TNode start,
            Func<TNode, IEnumerable<TNode>> getNeighbors,
            IEqualityComparer<TNode> comparer = null)
        {
            var reachable = new HashSet<TNode>(comparer);
            BreadthFirstSearch(start, getNeighbors, node => reachable.Add(node), comparer);
            return reachable;
        }
    }
}
