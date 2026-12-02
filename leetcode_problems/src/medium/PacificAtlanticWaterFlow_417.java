package medium;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;

public class PacificAtlanticWaterFlow_417 {
    public static void main(String[] args) {
        int[][] test = { { 1, 2, 2, 3, 5 }, { 3, 2, 3, 4, 4 }, { 2, 4, 5, 3, 1 }, { 6, 7, 1, 4, 5 },
                { 5, 1, 1, 2, 4 } };
        pacificAtlantic(test);
    }

    // Brute force
    public static List<List<Integer>> pacificAtlantic(int[][] heights) {
        List<List<Integer>> result = new ArrayList<List<Integer>>();
        for (int i = 0; i < heights.length; i++) {
            for (int j = 0; j < heights[0].length; j++) {
                boolean bool = helper(heights, i, j, Integer.MAX_VALUE, "", "pacific")
                        && helper(heights, i, j, Integer.MAX_VALUE, "", "atlantic");
                if (bool) {
                    List<Integer> temp = new ArrayList<>();
                    temp.add(i);
                    temp.add(j);
                    result.add(temp);
                }
            }
        }
        return result;
    }

    public static boolean helper(int[][] height, int row, int col, int previous,
            String visited, String str) {
        if (str.equals("pacific")) {
            if (row < 0 || col < 0) {
                return true;
            }
            if (row >= height.length || col >= height[0].length) {
                return false;
            }
        } else {
            if (row < 0 || col < 0) {
                return false;
            }
            if (row >= height.length || col >= height[0].length) {
                return true;
            }
        }

        if (visited.contains("(" + row + "," + col + ")")) {
            return false;
        }
        if (height[row][col] > previous) {
            return false;
        }

        else {
            visited += "(" + row + "," + col + ")";
            return helper(height, row, col + 1, height[row][col], visited, str) ||
                    helper(height, row, col - 1, height[row][col], visited, str) ||
                    helper(height, row + 1, col, height[row][col], visited, str) ||
                    helper(height, row - 1, col, height[row][col], visited, str);
        }
    }

    // Smart version create an 2D array record each node
    public List<List<Integer>> pacificAtlantic_2(int[][] heights) {
        boolean[][] pacific = new boolean[heights.length][heights[0].length];
        boolean[][] atlantic = new boolean[heights.length][heights[0].length];

        List<List<Integer>> result = new ArrayList<List<Integer>>();
        for (int i = 0; i < pacific.length; i++) {
            for (int j = 0; j < pacific[0].length; j++) {
                if (pacific[i][j] && atlantic[i][j]) {
                    List<Integer> temp = new ArrayList<>();
                    temp.add(i);
                    temp.add(j);
                    result.add(temp);
                }
            }
        }
        return result;
    }
}
