package medium;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.PriorityQueue;

public class KClosestPointsToOrigin {
    public static void main(String[] args) {

    }

    public int[][] kClosest(int[][] points, int k) {
        int[][] result = new int[k][2];
        Comparator<node> comparator = new DistanceComparator();
        PriorityQueue<node> queue = new PriorityQueue<node>(comparator);
        for (int i = 0; i < points.length; i++) {
            int val = points[i][0] * points[i][0] + points[i][1] * points[i][1];
            node n = new node(val, points[i][0], points[i][1]);
            queue.add(n);
        }
        for (int i = 0; i < k; i++) {
            node n = queue.poll();
            result[i][0] = n.pos[0];
            result[i][1] = n.pos[1];
        }
        return result;
    }

    public class node {
        int val;
        int[] pos = new int[2];

        public node(int val, int x, int y) {
            this.val = val;
            pos[0] = x;
            pos[1] = y;
        }
    }

    public class DistanceComparator implements Comparator<node> {
        @Override
        public int compare(node x, node y) {
            if (x.val < y.val) {
                return -1;
            }
            if (x.val > y.val) {
                return 1;
            }
            return 0;
        }
    }
}
