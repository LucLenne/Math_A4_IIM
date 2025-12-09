namespace UnitTestMatrice;

public class MatrixInt
{
    public int[,] matrix;
    public int NbLines;
    public int NbColumns;
    
    public int this[int x, int y]
    {
        get => matrix[x, y];
        set => matrix[x, y] = value;
    }
    
    
    public MatrixInt(int rows, int columns)
    {
        NbLines = rows;
        NbColumns = columns;
        matrix = new int[rows, columns];
    }
    public MatrixInt(MatrixInt m)
    {
        NbLines = m.NbLines;
        NbColumns = m.NbColumns;
        matrix = new int[m.NbLines, m.NbColumns];
        Array.Copy(m.matrix, matrix, m.matrix.Length);
    }
    public MatrixInt(int[,] matrix)
    {
        NbLines = matrix.GetLength(0);
        NbColumns = matrix.GetLength(1);
        this.matrix = matrix;
    }
    public int[,] ToArray2D()
    {
        return matrix;
    }

    public static MatrixInt Identity(int size)
    {
        MatrixInt m = new MatrixInt(size, size);
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (i != j)
                {
                    m.matrix[i, j] = 0;
                }
                else
                {
                    m.matrix[i, j] = 1;
                }
            }
        }
        return m;
    }
    public bool IsIdentity()
    {
        if( NbLines != NbColumns|| NbLines == 0) return false;
        for (int i = 0; i < NbColumns; i++)
        {
            for (int j = 0; j < NbColumns; j++)
            {
                if (i != j && matrix[i, j] != 0 || i == j && matrix[i, j] != 1)
                {
                    return false;
                }
            }
        }
        return true;
    }

    public void Multiply(int scalar)
    {
        for (int i = 0; i < NbLines; i++)
        {
            for (int j = 0; j < NbColumns; j++)
            {
                matrix[i, j] *= scalar;
            }
        }
    }
    public static MatrixInt Multiply(MatrixInt matrixInt, int scalar)
    {
        MatrixInt m = new MatrixInt(matrixInt);
        m.Multiply(scalar);
        return m;
    }
    public MatrixInt Multiply(MatrixInt matrixInt)
    {
        return MatrixInt.Multiply(this,matrixInt);
    }
    public static MatrixInt Multiply(MatrixInt m1, MatrixInt m2)
    {
        if (m1.NbColumns != m2.NbLines) throw new MatrixMultiplyException("Not the good size");
        MatrixInt m = new MatrixInt(m1.NbLines, m2.NbColumns);
        for (int i = 0; i < m1.NbLines ; i++)
        {
            for (int j = 0; j < m2.NbColumns; j++)
            {
                m[i, j] = 0;
                for (int k = 0; k < m1.NbColumns; k++)
                {
                    m[i, j] += m1[i, k] * m2[k, j];
                }
            }
        }
        return m;
    }
    
    public static MatrixInt operator *(MatrixInt matrixInt, int scalar)
    {
        MatrixInt m = new MatrixInt(matrixInt);
        m.Multiply(scalar);
        return m;
    }
    public static MatrixInt operator *(int scalar,MatrixInt matrixInt)
    {
        MatrixInt m = new MatrixInt(matrixInt);
        m.Multiply(scalar);
        return m;
    }
    public static MatrixInt operator *(MatrixInt m1, MatrixInt m2)
    {
        return MatrixInt.Multiply(m1, m2);
    }
    
    public void Subtract()
    {
        for (int i = 0; i < NbLines; i++)
        {
            for (int j = 0; j < NbColumns; j++)
            {
                matrix[i, j]  = -matrix[i, j];
            }
        }
    }
    public static MatrixInt operator -(MatrixInt matrixInt)
    {
        MatrixInt m = new MatrixInt(matrixInt);
        m.Subtract();
        return m;
    }
    public static MatrixInt operator -(MatrixInt matrixInt1,MatrixInt m2)
    {
        MatrixInt m1 = new MatrixInt(matrixInt1);
        if (m1.NbLines != m2.NbLines || m1.NbColumns != m2.NbColumns) throw new MatrixSumException("Can't substracte these values together");
        for (int i = 0; i < m1.NbLines; i++)
        {
            for (int j = 0; j < m1.NbColumns; j++)
            {
                m1.matrix[i, j] -= m2.matrix[i, j];
            }
        }
        return m1;
    }
    public void Add(MatrixInt m)
    {
        if (m.NbLines != NbLines || m.NbColumns != NbColumns) throw new MatrixSumException("Can't add these values together");
        for (int i = 0; i < NbLines; i++)
        {
            for (int j = 0; j < NbColumns; j++)
            {
                matrix[i, j] += m.matrix[i, j];
            }
        }
    }
    public static MatrixInt Add(MatrixInt matrixInt1, MatrixInt m2)
    {
        MatrixInt m1 = new MatrixInt(matrixInt1);
        if (m1.NbLines != m2.NbLines || m1.NbColumns != m2.NbColumns) throw new MatrixSumException("Can't add these values together");
        for (int i = 0; i < m1.NbLines; i++)
        {
            for (int j = 0; j < m1.NbColumns; j++)
            {
                m1.matrix[i, j] += m2.matrix[i, j];
            }
        }
        return m1;
    }
    public static MatrixInt operator +(MatrixInt matrixInt1,MatrixInt matrixInt2)
    {
        return MatrixInt.Add(matrixInt1,matrixInt2);
    }

    public static MatrixInt Transpose(MatrixInt matrixInt)
    {
        MatrixInt m = new MatrixInt(matrixInt.NbColumns, matrixInt.NbLines);
        for (int i = 0; i < m.NbLines; i++)
        {
            for (int j = 0; j < m.NbColumns; j++)
            {
                m[i,j] = matrixInt[j, i];
            }
        }
        return m;
    }
    public MatrixInt Transpose()
    {
        return Transpose(this);
    }
    
    public static MatrixInt GenerateAugmentedMatrix(MatrixInt m1, MatrixInt m2)
    {
        if (m1.NbLines != m2.NbLines)
        {
            throw new ArgumentException("Les matrices doivent avoir le même nombre de lignes.");
        }
        int nbRows = m1.NbLines;
        int nbColumns = m1.NbColumns + m2.NbColumns;
    
        int[,] augmentedArray = new int[nbRows, nbColumns];
        for (int i = 0; i < nbRows; i++)
        {
            for (int j = 0; j < m1.NbColumns; j++)
            {
                augmentedArray[i, j] = m1.matrix[i, j];
            }
        }
        for (int i = 0; i < nbRows; i++)
        {
            for (int j = 0; j < m2.NbColumns; j++)
            {
                augmentedArray[i, m1.NbColumns + j] = m2.matrix[i, j];
            }
        }
        return new MatrixInt(augmentedArray);
    }
    public (MatrixInt, MatrixInt) Split(int columnIndex)
    {
        int splitIndex = columnIndex+1;
        if (columnIndex < 0 || columnIndex >= NbColumns)throw new ArgumentOutOfRangeException(nameof(columnIndex), "Invalid column index");
        int[,] m1Array = new int[NbLines, splitIndex];
        for (int i = 0; i < NbLines; i++)
        {
            for (int j = 0; j < splitIndex; j++)
            {
                m1Array[i, j] = matrix[i, j];
            }
        }
        MatrixInt m1 = new MatrixInt(m1Array);
        int[,] m2Array = new int[NbLines, NbColumns - splitIndex]; 
        for (int i = 0; i < NbLines; i++)
        {
            for (int j = splitIndex; j < NbColumns; j++)
            {
                m2Array[i, j - splitIndex] = matrix[i, j];
            }
        }
        MatrixInt m2 = new MatrixInt(m2Array);
        return (m1, m2);
    }

}
public class MatrixFloat
{
    public float[,] matrix;
    public int NbLines;
    public int NbColumns;
    
    public float this[int x, int y]
    {
        get => matrix[x, y];
        set => matrix[x, y] = value;
    }
    public MatrixFloat(float[,] matrix)
    {
        NbLines = matrix.GetLength(0);
        NbColumns = matrix.GetLength(1);
        this.matrix = matrix;
    }
    public MatrixFloat(int rows, int columns)
    {
        NbLines = rows;
        NbColumns = columns;
        matrix = new float[rows, columns];
    }
    public float[,] ToArray2D()
    {
        return matrix;
    }
    public static MatrixFloat operator * (MatrixFloat m1, MatrixFloat m2)
    {
        return MatrixFloat.Multiply(m1, m2);
    }
    public MatrixFloat(
        double M11, double M12, double M13, double M14,
        double M21, double M22, double M23, double M24,
        double M31, double M32, double M33, double M34,
        double M41, double M42, double M43, double M44) 
        : this(4, 4)
    {
        matrix[0, 0] = (float)M11; matrix[0, 1] = (float)M12; matrix[0, 2] = (float)M13; matrix[0, 3] = (float)M14;
        matrix[1, 0] = (float)M21; matrix[1, 1] = (float)M22; matrix[1, 2] = (float)M23; matrix[1, 3] = (float)M24;
        matrix[2, 0] = (float)M31; matrix[2, 1] = (float)M32; matrix[2, 2] = (float)M33; matrix[2, 3] = (float)M34;
        matrix[3, 0] = (float)M41; matrix[3, 1] = (float)M42; matrix[3, 2] = (float)M43; matrix[3, 3] = (float)M44;
    }
    public static MatrixFloat Multiply(MatrixFloat m1, MatrixFloat m2)
    {
        if (m1.NbColumns != m2.NbLines) throw new MatrixMultiplyException("Not the good size");
        MatrixFloat m = new MatrixFloat(m1.NbLines, m2.NbColumns);
        for (int i = 0; i < m1.NbLines ; i++)
        {
            for (int j = 0; j < m2.NbColumns; j++)
            {
                m[i, j] = 0;
                for (int k = 0; k < m1.NbColumns; k++)
                {
                    m[i, j] += m1[i, k] * m2[k, j];
                }
            }
        }
        return m;
    }
    public MatrixFloat InvertByRowReduction()
    {
         return MatrixFloat.InvertByRowReduction(this);
    }
    public static MatrixFloat InvertByRowReduction(MatrixFloat matrixFloat)
    {
        int n = matrixFloat.NbLines;
        if (n != matrixFloat.NbColumns)
            throw new MatrixInvertException("Matrix isn't a square");
        float[,] A = (float[,])matrixFloat.ToArray2D().Clone();
        float[,] I = new float[n, n];
        for (int i = 0; i < n; i++) I[i, i] = 1f;

        for (int i = 0; i < n; i++)
        {
            if (Math.Abs(A[i, i]) < 1e-6f)
            {
                int swapRow = -1;
                for (int r = i + 1; r < n; r++)
                    if (Math.Abs(A[r, i]) > 1e-6f) { swapRow = r; break; }

                if (swapRow == -1)
                    throw new MatrixInvertException("Matrix is singular");
                for (int c = 0; c < n; c++)
                {
                    (A[i, c], A[swapRow, c]) = (A[swapRow, c], A[i, c]);
                    (I[i, c], I[swapRow, c]) = (I[swapRow, c], I[i, c]);
                }
            }
            float pivot = A[i, i];
            if (Math.Abs(pivot) < 1e-6f)
                throw new MatrixInvertException("Matrix is singular");

            for (int c = 0; c < n; c++)
            {
                A[i, c] /= pivot;
                I[i, c] /= pivot;
            }
            for (int r = 0; r < n; r++)
            {
                if (r == i) continue;
                float factor = A[r, i];
                for (int c = 0; c < n; c++)
                {
                    A[r, c] -= factor * A[i, c];
                    I[r, c] -= factor * I[i, c];
                }
            }
        }

        return new MatrixFloat(I);
    }

    public MatrixFloat SubMatrix(int rowIndex, int columnIndex)
    {
        return SubMatrix(this, rowIndex, columnIndex);
    }
    public static MatrixFloat SubMatrix(MatrixFloat m, int rowIndex, int columnIndex)
    {
        int nRows = m.NbLines;
        int nCols = m.NbColumns;

        if (nRows != nCols)
            throw new MatrixInvertException("matrix isn't a square");

        float[,] result = new float[nRows - 1, nCols - 1];
        int r2 = 0;
        for (int r = 0; r < nRows; r++)
        {
            if (r == rowIndex) continue;
            int c2 = 0;
            for (int c = 0; c < nCols; c++)
            {
                if (c == columnIndex) continue; 
                result[r2, c2] = m[r, c];
                c2++;
            }
            r2++;
        }

        return new MatrixFloat(result);
    }

    public static MatrixFloat Identity(int size)
    {
        float[,] m = new float[size, size];
        for (int i = 0; i < size; i++)
            m[i, i] = 1f;
        return new MatrixFloat(m);
    }
    
    public static float Determinant(MatrixFloat m)
    {
        if (m.NbLines != m.NbColumns)
            throw new MatrixInvertException("matrix isn't a square");

        int n = m.NbLines;
        
        if (n == 1)
            return m[0, 0];

        if (n == 2)
            return m[0, 0] * m[1, 1] - m[0, 1] * m[1, 0];
        
        float det = 0f;
        for (int c = 0; c < n; c++)
        {
            MatrixFloat sub = SubMatrix(m, 0, c);
            float cofactor = ((c % 2 == 0) ? 1f : -1f) * m[0, c];
            det += cofactor * Determinant(sub);
        }

        return det;
    }

    public MatrixFloat Adjugate()
    {
        return Adjugate(this);
    }
    public static MatrixFloat Adjugate(MatrixFloat m)
    {
        if (m.NbLines != m.NbColumns)
            throw new MatrixInvertException("matrix isn't a square");

        int n = m.NbLines;
        float[,] cofactors = new float[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                MatrixFloat sub = SubMatrix(m, i, j);
                float det = Determinant(sub);
                cofactors[i, j] = ((i + j) % 2 == 0 ? 1f : -1f) * det;
            }
        }
        float[,] adj = new float[n, n];
        for (int i = 0; i < n; i++)
        for (int j = 0; j < n; j++)
            adj[i, j] = cofactors[j, i];

        return new MatrixFloat(adj);
    }

    public MatrixFloat InvertByDeterminant()
    {
        return InvertByDeterminant(this);
    }
    public static MatrixFloat InvertByDeterminant(MatrixFloat m)
{
    if (m.NbLines != m.NbColumns)
        throw new MatrixInvertException("matrix isn't a square");

    //Cas particulier : matrice de transformation homogène 4x4
    if (m.NbLines == 4 && m.NbColumns == 4 &&
        Math.Abs(m[3, 0]) < 1e-6f &&
        Math.Abs(m[3, 1]) < 1e-6f &&
        Math.Abs(m[3, 2]) < 1e-6f &&
        Math.Abs(m[3, 3] - 1f) < 1e-6f)
    {
        // Extraction de la partie rotation/scale (R) et translation (T)
        float[,] R = new float[3, 3];
        float[] T = new float[3];

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                R[i, j] = m[i, j];
            T[i] = m[i, 3];
        }

        // Calcul de R inverse (via ta fonction InvertByRowReduction)
        MatrixFloat Rm = new MatrixFloat(R);
        MatrixFloat Rinv = InvertByRowReduction(Rm);

        // Calcul de la nouvelle translation : -R⁻¹ * T
        float[] newT = new float[3];
        for (int i = 0; i < 3; i++)
        {
            newT[i] = -(Rinv[i, 0] * T[0] + Rinv[i, 1] * T[1] + Rinv[i, 2] * T[2]);
        }

        // Construction de la matrice inverse finale
        float[,] invM = new float[4, 4];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                invM[i, j] = Rinv[i, j];
            invM[i, 3] = newT[i];
        }
        invM[3, 0] = 0f;
        invM[3, 1] = 0f;
        invM[3, 2] = 0f;
        invM[3, 3] = 1f;

        return new MatrixFloat(invM);
    }

    // Cas général : matrice mathématique
    float det = MatrixFloat.Determinant(m);
    if (Math.Abs(det) < 1e-6f)
        throw new MatrixInvertException("Matrix is singular");

    MatrixFloat adj = Adjugate(m); // ta fonction Adjugate() est correcte (elle transpose bien)
    MatrixFloat inv = new MatrixFloat(new float[m.NbLines, m.NbColumns]);

    for (int i = 0; i < m.NbLines; i++)
    {
        for (int j = 0; j < m.NbColumns; j++)
        {
            inv[i, j] = adj[i, j] / det;
        }
    }

    return inv;
}

}

public class Vector4
{
    public float x, y, z, w;
    
    
    public Vector4(float X, float Y, float Z, float W)
    {
        x = X;
        y = Y;
        z = Z;
        w = W;
    }
    public Vector4(Vector4 v)
    {
        x = v.x;
        y = v.y;
        z = v.z;
        w = v.w;
    }
    public Vector4()
    {
        
    }

    public static Vector4 operator *(MatrixFloat m, Vector4 v)
    {
        if (m.NbColumns != 4 || m.NbLines != 4)
            throw new MatrixInvertException("Matrix must be 4x4 to multiply a Vector4");

        return new Vector4(
            m[0,0] * v.x + m[0,1] * v.y + m[0,2] * v.z + m[0,3] * v.w,
            m[1,0] * v.x + m[1,1] * v.y + m[1,2] * v.z + m[1,3] * v.w,
            m[2,0] * v.x + m[2,1] * v.y + m[2,2] * v.z + m[2,3] * v.w,
            m[3,0] * v.x + m[3,1] * v.y + m[3,2] * v.z + m[3,3] * v.w
        );
    }

}
public class Transform
{
    #region Constructor
    public Transform()
    {
        UpdateTranslationMatrix();
        UpdateRotationMatrix(_localRotation);
        UpdateLocalScaleMatrix(_localScale);
        UpdateLocalToWorldMatrix();
    }
    #endregion

    #region Position
    private Vector3 _localPosition = new Vector3();
    public Vector3 LocalPosition
    {
        get => _localPosition;
        set
        {
            _localPosition = value;
            UpdateTranslationMatrix();
            UpdateLocalToWorldMatrix();
        }
    }
    public MatrixFloat LocalTranslationMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    private void UpdateTranslationMatrix()
    {
        LocalTranslationMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
        LocalTranslationMatrix.matrix[0, 3] = (float)_localPosition.x;
        LocalTranslationMatrix.matrix[1, 3] = (float)_localPosition.y;
        LocalTranslationMatrix.matrix[2, 3] = (float)_localPosition.z;
    }
    #endregion

    #region Rotation
    private Vector3 _localRotation = new Vector3();
    public Vector3 LocalRotation
    {
        get => _localRotation;
        set
        {
            _localRotation = value;
            UpdateRotationMatrix(_localRotation);
            UpdateLocalToWorldMatrix();
        }
    }
    public MatrixFloat LocalRotationMatrix
    {
        get => _localRotationMatrix;
        private set => _localRotationMatrix = value;
    }
    private MatrixFloat _localRotationMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    private MatrixFloat _localRotationXMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    private MatrixFloat _localRotationYMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    private MatrixFloat _localRotationZMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    public MatrixFloat LocalRotationXMatrix
    {
        get => _localRotationXMatrix;
        private set => _localRotationXMatrix = value;
    }
    public MatrixFloat LocalRotationYMatrix
    {
        get => _localRotationYMatrix;
        private set => _localRotationYMatrix = value;
    }
    public MatrixFloat LocalRotationZMatrix
    {
        get => _localRotationZMatrix;
        private set => _localRotationZMatrix = value;
    }
    
    public Quaternion LocalRotationQuaternion
    {
        get
        {
            return Quaternion.Euler((float)_localRotation.x, (float)_localRotation.y, (float)_localRotation.z);
        }
        set
        {
            _localRotation = value.EulerAngles;
            UpdateRotationMatrix(_localRotation); 
            UpdateLocalToWorldMatrix();
        }
    }
    private void UpdateRotationMatrix(Vector3 rotation)
    {
        UpdateRotationXMatrix((float)rotation.x);
        UpdateRotationYMatrix((float)rotation.y);
        UpdateRotationZMatrix((float)rotation.z);
        // Convention Y * X * Z (pour coller à tes tests)
        _localRotationMatrix = _localRotationYMatrix * _localRotationXMatrix * _localRotationZMatrix;
    }
    private void UpdateRotationXMatrix(float angle)
    {
        _localRotationXMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
        if (angle == 0) return;
        float rad = Single.DegreesToRadians(angle);
        _localRotationXMatrix.matrix[1, 1] = float.Cos(rad);
        _localRotationXMatrix.matrix[1, 2] = -float.Sin(rad);
        _localRotationXMatrix.matrix[2, 1] = float.Sin(rad);
        _localRotationXMatrix.matrix[2, 2] = float.Cos(rad);
    }
    private void UpdateRotationYMatrix(float angle)
    {
        _localRotationYMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
        if (angle == 0) return;
        float rad = Single.DegreesToRadians(angle);
        _localRotationYMatrix.matrix[0, 0] = float.Cos(rad);
        _localRotationYMatrix.matrix[0, 2] = float.Sin(rad);
        _localRotationYMatrix.matrix[2, 0] = -float.Sin(rad);
        _localRotationYMatrix.matrix[2, 2] = float.Cos(rad);
    }
    private void UpdateRotationZMatrix(float angle)
    {
        _localRotationZMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
        if (angle == 0) return;
        float rad = Single.DegreesToRadians(angle);
        _localRotationZMatrix.matrix[0, 0] = float.Cos(rad);
        _localRotationZMatrix.matrix[0, 1] = -float.Sin(rad);
        _localRotationZMatrix.matrix[1, 0] = float.Sin(rad);
        _localRotationZMatrix.matrix[1, 1] = float.Cos(rad);
    }
    #endregion

    #region Scale
    private Vector3 _localScale = new Vector3(1f, 1f, 1f);
    public Vector3 LocalScale
    {
        get => _localScale;
        set
        {
            _localScale = value;
            UpdateLocalScaleMatrix(_localScale);
            UpdateLocalToWorldMatrix();
        }
    }
    private MatrixFloat _localScaleMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    public MatrixFloat LocalScaleMatrix
    {
        get => _localScaleMatrix;
        private set => _localScaleMatrix = value;
    }
    private void UpdateLocalScaleMatrix(Vector3 localScale)
    {
        _localScaleMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
        _localScaleMatrix[0, 0] = (float)localScale.x;
        _localScaleMatrix[1, 1] = (float)localScale.y;
        _localScaleMatrix[2, 2] = (float)localScale.z;
    }
    #endregion

    #region World/Local
    public MatrixFloat LocalToWorldMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    public MatrixFloat WorldToLocalMatrix = new MatrixFloat(MatrixFloat.Identity(4).matrix);
    private void UpdateLocalToWorldMatrix()
    {
        MatrixFloat localMatrix = LocalTranslationMatrix * LocalRotationMatrix * LocalScaleMatrix;
        if (parent != null)
            LocalToWorldMatrix = parent.LocalToWorldMatrix * localMatrix;
        else
            LocalToWorldMatrix = localMatrix;
        UpdateWorldToLocalMatrix();
        UpdateWorldPosition();
    }
    private void UpdateWorldToLocalMatrix()
    {
        WorldToLocalMatrix = LocalToWorldMatrix.InvertByRowReduction();
    }
    #endregion

    #region Parent/Child
    private Transform parent;
    private Vector3 _worldPosition = new Vector3(0f, 0f, 0f);
    public Vector3 WorldPosition
    {
        get => _worldPosition;
        set
        {
            _worldPosition = value;
            UpdateLocalPositionFromWorldPosition();
            UpdateLocalToWorldMatrix();
        }
    }
    public void SetParent(Transform pParent)
    {
        parent = pParent;
        UpdateLocalToWorldMatrix();
    }
    private void UpdateWorldPosition()
    {
        _worldPosition.x = LocalToWorldMatrix[0, 3];
        _worldPosition.y = LocalToWorldMatrix[1, 3];
        _worldPosition.z = LocalToWorldMatrix[2, 3];
    }
    private void UpdateLocalPositionFromWorldPosition()
    {
        if (parent != null)
        {
            MatrixFloat worldPosMatrix = new MatrixFloat(new float[4, 4]
            {
                { 1, 0, 0, (float)_worldPosition.x },
                { 0, 1, 0, (float)_worldPosition.y },
                { 0, 0, 1, (float)_worldPosition.z },
                { 0, 0, 0, 1 }
            });
            MatrixFloat localPosMatrix = parent.WorldToLocalMatrix * worldPosMatrix;
            _localPosition.x = localPosMatrix[0, 3];
            _localPosition.y = localPosMatrix[1, 3];
            _localPosition.z = localPosMatrix[2, 3];
        }
        else
        {
            _localPosition = _worldPosition;
        }
        UpdateTranslationMatrix();
    }
    #endregion
}

public struct Quaternion
{
    public Vector3 vector;
    public double w;
    public double x
    {
        get { return vector.x; }
        set { vector.x = value; }
    }
    public double y
    {
        get { return vector.y; }
        set { vector.y = value; }
    }
    public double z
    {
        get { return vector.z; }
        set { vector.z = value; }
    }

    public MatrixFloat Matrix
    {
        get 
        {
            double x2 = x * x;
            double y2 = y * y;
            double z2 = z * z;
            double twoXY = 2f * x * y;
            double twoXZ = 2f * x * z;
            double twoYZ = 2f * y * z;
            double twoWX = 2f * w * x;
            double twoWY = 2f * w * y;
            double twoWZ = 2f * w * z;

            return new MatrixFloat(
                1f - 2f * (y2 + z2), twoXY - twoWZ, twoXZ + twoWY, 0f, 
                twoXY + twoWZ, 1f - 2f * (x2 + z2), twoYZ - twoWX, 0f, 
                twoXZ - twoWY, twoYZ + twoWX, 1f - 2f * (x2 + y2), 0f, 
                0f, 0f, 0f, 1f
            );
        }
    }
    
    public static Vector3 operator *(Quaternion q, Vector3 v)
    {
        Quaternion p = new Quaternion(v.x, v.y, v.z, 0.0f);
        Quaternion q_inverse = q.Conjugate();
        Quaternion rotatedQ = q * p * q_inverse;
        return new Vector3(rotatedQ.x, rotatedQ.y, rotatedQ.z);
    }

    public static Quaternion operator*(Quaternion q1, Quaternion q2)
    {
        double x = q1.w * q2.x + q1.x * q2.w + q1.y * q2.z - q1.z * q2.y;
        double y = q1.w * q2.y - q1.x * q2.z + q1.y * q2.w + q1.z * q2.x;
        double z = q1.w * q2.z + q1.x * q2.y - q1.y * q2.x + q1.z * q2.w;
        double w = q1.w * q2.w - q1.x * q2.x - q1.y * q2.y - q1.z * q2.z;
        return new Quaternion(x, y, z, w);
    }
    
    public static Quaternion Euler(float xAngle, float yAngle, float zAngle)
    {
        Quaternion qRZ = Quaternion.AngleAxis(zAngle, new Vector3(0f, 0f, 1f));
        Quaternion qRX = Quaternion.AngleAxis(xAngle, new Vector3(1f, 0f, 0f));
        Quaternion qRY = Quaternion.AngleAxis(yAngle, new Vector3(0f, 1f, 0f));
        return qRY * qRX * qRZ;
    }
    public Vector3 EulerAngles
{
    get
    {
        double x_angle, y_angle, z_angle;
        
        double sin_x = 2f * (w * x - y * z);
        if (Math.Abs(sin_x) >= 0.999f)
        {
            x_angle = (Math.PI / 2f) * Math.Sign(sin_x);
            y_angle = 0f;
            z_angle = Math.Atan2(2f * x * y + 2f * w * z, 1f - 2f * (y * y + z * z));
        }
        else
        {
            x_angle = Math.Asin(sin_x); 
            y_angle = Math.Atan2(2f * (w * y + x * z), 1f - 2f * (x * x + y * y));
            z_angle = Math.Atan2(2f * (w * z + x * y), 1f - 2f * (x * x + z * z)); 
        }
        const double radToDeg = 180f / Math.PI;
        return new Vector3(x_angle * radToDeg, y_angle * radToDeg, z_angle * radToDeg);
    }
}
    public Quaternion Conjugate()
    {
        return new Quaternion(-x, -y, -z, w);
    }
    public static Quaternion Identity()
    {
        return new Quaternion(0, 0, 0, 1);
    }
    
    public Quaternion(double X = 0, double Y = 0, double Z = 0, double W = 0)
    {
        vector = new Vector3(X, Y, Z); 
        w = W;
    }
    
    public Quaternion(Vector3 vec, double W = 1)
    {
        vector = vec; 
        w = W;
    }

    public static Quaternion AngleAxis(float angle, Vector3 axis)
    {
        float angleRad = angle * (float)(Math.PI / 180.0);
        Vector3 normalizedAxis = axis.Normalize(); 
        double halfAngle = angleRad / 2.0;
        float w_component = (float)Math.Cos(halfAngle);
        double vector_scale = Math.Sin(halfAngle);
        Vector3 vecFinal = new Vector3();
        vecFinal.x = (float)(normalizedAxis.x * vector_scale);
        vecFinal.y = (float)(normalizedAxis.y * vector_scale);
        vecFinal.z = (float)(normalizedAxis.z * vector_scale);
        return new Quaternion(vecFinal, w_component);
    }
}

public struct Vector3
{
    public double x;
    public double y;
    public double z;
    
    public Vector3(double X, double Y, double Z)
    {
        x = X;
        y = Y;
        z = Z;
    }
    public double Magnitude()
    {
        return Math.Sqrt((x * x) + (y * y) + (z * z));
    }
    public Vector3 Normalize()
    {
        double length = this.Magnitude();
        if (length == 0f)
        {
            return new Vector3(0f, 0f, 0f); 
        }
        double scale = 1f / length;
        return new Vector3(x * scale, y * scale, z * scale);
    }
}

public class MatrixRowReductionAlgorithm
{
    public static (MatrixFloat m1, MatrixFloat m2) Apply(MatrixFloat m1, MatrixFloat m2)
    {
        for (int i = 0; i < m1.NbLines; i++)
        {
            int indexMax = i;
            for (int j = i + 1; j < m1.NbLines; j++) // trouver le valeur max dans la colonne
            {
                if (Math.Abs(m1.matrix[j, i]) > Math.Abs(m1.matrix[indexMax, i]))
                {
                    indexMax = j;
                }
            }
            float pivot = m1.matrix[indexMax, i];
            if (Math.Abs(pivot) < 1e-12)
            {
                continue;
            }
            
            if (i != indexMax) // swipe si nécessaire
            {
                MatrixElementaryOperations.SwapLines(m1, indexMax, i);
                MatrixElementaryOperations.SwapLines(m2, indexMax, i);
            }

            pivot = m1.matrix[i, i];
            for (int j = 0; j < m1.NbColumns; j++)
            {
                m1.matrix[i, j] /= pivot;
            }
            m2.matrix[i, 0] /= pivot;

            for (int j = 0; j < m1.NbLines; j++) // multiplier les autres lignes
            {
                if (j == i) continue;
                float factor = m1.matrix[j, i];
                for (int k = 0; k < m1.NbColumns; k++)
                {
                    m1.matrix[j, k] -= factor * m1.matrix[i, k];
                }
                m2.matrix[j, 0] -= factor * m2.matrix[i, 0];
            }
        }
        return (m1, m2);
    }
}
public class MatrixElementaryOperations
{

    public static void SwapLines(MatrixInt m, int i, int j)
    {
        if (i < 0 || i >= m.NbLines || j < 0 || j >= m.NbLines)
        {
            throw new ArgumentOutOfRangeException("Invalid index in swap lines");
        }
        
        for (int col = 0; col < m.NbColumns; col++)
        {
            (m[i, col], m[j, col]) = (m[j, col], m[i, col]);
        }
    }
    public static void SwapLines(MatrixFloat m, int i, int j)
    {
        if (i < 0 || i >= m.NbLines || j < 0 || j >= m.NbLines)
        {
            throw new ArgumentOutOfRangeException("Invalid index in swap lines");
        }
        
        for (int col = 0; col < m.NbColumns; col++)
        {
            (m[i, col], m[j, col]) = (m[j, col], m[i, col]);
        }
    }
    
    public static void SwapColumns(MatrixInt m, int i, int j)
    {
        if (i < 0 || i >= m.NbLines || j < 0 || j >= m.NbColumns)
        {
            throw new ArgumentOutOfRangeException("Invalid index in swap columns");
        }
        for (int row = 0; row < m.NbLines; row++)
        {
            (m[row, i], m[row, j]) = (m[row, j], m[row, i]);
        }
    }
    public static void SwapColumns(MatrixFloat m, int i, int j)
    {
        if (i < 0 || i >= m.NbLines || j < 0 || j >= m.NbColumns)
        {
            throw new ArgumentOutOfRangeException("Invalid index in swap columns");
        }
        for (int row = 0; row < m.NbLines; row++)
        {
            (m[row, i], m[row, j]) = (m[row, j], m[row, i]);
        }
    }

    public static void MultiplyLine(MatrixInt m, int pos, int scalar)
    {
        if(scalar == 0) throw new MatrixScalarZeroException("Can't multiply by 0");
        if (pos > m.NbColumns || pos < 0) throw new MatrixScalarZeroException("Bad position");
        for (int i = 0; i < m.NbColumns; i++)
        {
            m.matrix[pos, i] *= scalar;
        }
    }
    public static void MultiplyLine(MatrixFloat m, int pos, int scalar)
    {
        if(scalar == 0) throw new MatrixScalarZeroException("Can't multiply by 0");
        if (pos > m.NbColumns || pos < 0) throw new MatrixScalarZeroException("Bad position");
        for (int i = 0; i < m.NbColumns; i++)
        {
            m.matrix[pos, i] *= scalar;
        }
    }
    
    public static void MultiplyColumn(MatrixInt m, int pos, int scalar)
    {
        if (scalar == 0)throw new MatrixScalarZeroException("Can't multiply by 0");
        if (pos < 0 || pos >= m.NbColumns)throw new MatrixScalarZeroException("Bad position");
        
        for (int i = 0; i < m.NbLines; i++)
        {
            m.matrix[i, pos] *= scalar;
        }
    }
    public static void MultiplyColumn(MatrixFloat m, int pos, int scalar)
    {
        if (scalar == 0)throw new MatrixScalarZeroException("Can't multiply by 0");
        if (pos < 0 || pos >= m.NbColumns)throw new MatrixScalarZeroException("Bad position");
        
        for (int i = 0; i < m.NbLines; i++)
        {
            m.matrix[i, pos] *= scalar;
        }
    }
    public static void AddLineToAnother(MatrixInt m, int fromLine, int toLine, int scalar)
    {
        if (fromLine < 0 || fromLine >= m.NbLines || toLine < 0 || toLine >= m.NbLines)
            throw new ArgumentOutOfRangeException("Invalid index in AddLineToAnother");
        for (int i = 0; i < m.NbColumns; i++)
        {
            m.matrix[toLine, i] += m.matrix[fromLine, i] * scalar;
        }
    }
    public static void AddLineToAnother(MatrixFloat m, int fromLine, int toLine, int scalar)
    {
        if (fromLine < 0 || fromLine >= m.NbLines || toLine < 0 || toLine >= m.NbLines)
            throw new ArgumentOutOfRangeException("Invalid index in AddLineToAnother");
        for (int i = 0; i < m.NbColumns; i++)
        {
            m.matrix[toLine, i] += m.matrix[fromLine, i] * scalar;
        }
    }
    
    public static void AddColumnToAnother(MatrixInt m, int fromColumn, int toColumn, int scalar)
    {
        if (fromColumn < 0 || fromColumn >= m.NbColumns || toColumn < 0 || toColumn >= m.NbColumns)
            throw new ArgumentOutOfRangeException("Invalid index in AddColumnToAnother");
        for (int i = 0; i < m.NbLines; i++)
        {
            m.matrix[i, toColumn] += m.matrix[i, fromColumn] * scalar;
        }
    }
    public static void AddColumnToAnother(MatrixFloat m, int fromColumn, int toColumn, int scalar)
    {
        if (fromColumn < 0 || fromColumn >= m.NbColumns || toColumn < 0 || toColumn >= m.NbColumns)
            throw new ArgumentOutOfRangeException("Invalid index in AddColumnToAnother");
        for (int i = 0; i < m.NbLines; i++)
        {
            m.matrix[i, toColumn] += m.matrix[i, fromColumn] * scalar;
        }
    }
}

public class MatrixSumException : Exception
{
    public MatrixSumException() { }
    public MatrixSumException(string message) : base(message) { }
    public MatrixSumException(string message, Exception inner) : base(message, inner) { }
}
public class MatrixMultiplyException : Exception
{
    public MatrixMultiplyException() { }
    public MatrixMultiplyException(string message) : base(message) { }
    public MatrixMultiplyException(string message, Exception inner) : base(message, inner) { }
}
public class MatrixScalarZeroException : Exception
{
    public MatrixScalarZeroException() { }
    public MatrixScalarZeroException(string message) : base(message) { }
    public MatrixScalarZeroException(string message, Exception inner) : base(message, inner) { }
}
public class MatrixInvertException : Exception
{
    public MatrixInvertException() { }
    public MatrixInvertException(string message) : base(message) { }
    public MatrixInvertException(string message, Exception inner) : base(message, inner) { }
}
