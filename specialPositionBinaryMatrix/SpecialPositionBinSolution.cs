namespace specialPositionBinaryMatrix
{
    public class SpecialPositionBinSolution
    {
        public int NumSpecial(int[][] mat)
        {
            int result = 0;
            for (int i = 0; i < mat.Length; i++)
            {
                if (mat[i].Sum() == 1)
                {
                    for (int j = 0; j < mat[i].Length; j++)
                    {
                        if (mat[i][j] == 1)
                        {
                            
                            int numOfOnes = 0;
                            for (int k = 0; k < mat.Length; k++)
                            {
                                if (mat[k][j] == 1)
                                {
                                    numOfOnes++;
                                    if (numOfOnes==2)
                                    {
                                        break;
                                    }
                                }
                            }

                            if (numOfOnes==1)
                            {
                                result++;
                            }

                        }
                    }
                }
            }

            return result;

        }
    }
}
