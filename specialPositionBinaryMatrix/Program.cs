using specialPositionBinaryMatrix;

Console.WriteLine("Hello, World!");
SpecialPositionBinSolution solution = new SpecialPositionBinSolution();
//solution.NumSpecial(new int[][] { 
//    new int[] { 0,0,0,0,0,1,0,0 }, 
//    new int[] { 0,0,0,0,1,0,0,1}, 
//    new int[] { 0, 0, 0, 0, 1, 0, 0, 0 },
//    new int[] { 1,0,0,0,1,0,0,0 },
//    new int[] { 0,0,1,1,0,0,0,0},});

solution.NumSpecial(new int[][] {
    new int[] { 1,0,0 },
    new int[] { 0,0,1},
    new int[] { 1,0,0},});