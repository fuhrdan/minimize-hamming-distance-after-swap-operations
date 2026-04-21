//*****************************************************************************
//** 1722. Minimize Hamming Distance After Swap Operations          leetcode **
//*****************************************************************************

int* g_roots;

int find(int* parent, int x)
{
    while (parent[x] != x)
    {
        parent[x] = parent[parent[x]];
        x = parent[x];
    }
    return x;
}

void unite(int* parent, int* rank, int a, int b)
{
    int pa = find(parent, a);
    int pb = find(parent, b);

    if (pa == pb)
    {
        return;
    }

    if (rank[pa] < rank[pb])
    {
        parent[pa] = pb;
    }
    else if (rank[pa] > rank[pb])
    {
        parent[pb] = pa;
    }
    else
    {
        parent[pb] = pa;
        rank[pa]++;
    }
}

int cmp(const void* a, const void* b)
{
    int i = *(int*)a;
    int j = *(int*)b;

    return g_roots[i] - g_roots[j];
}

int minimumHammingDistance(int* source, int sourceSize, int* target, int targetSize, int** allowedSwaps, int allowedSwapsSize, int* allowedSwapsColSize)
{
    int i = 0;

    int* parent = (int*)malloc(sizeof(int) * sourceSize);
    int* rank = (int*)calloc(sourceSize, sizeof(int));

    for (i = 0; i < sourceSize; i++)
    {
        parent[i] = i;
    }

    for (i = 0; i < allowedSwapsSize; i++)
    {
        unite(parent, rank, allowedSwaps[i][0], allowedSwaps[i][1]);
    }

    int* roots = (int*)malloc(sizeof(int) * sourceSize);
    for (i = 0; i < sourceSize; i++)
    {
        roots[i] = find(parent, i);
    }

    g_roots = roots;

    int* idx = (int*)malloc(sizeof(int) * sourceSize);
    for (i = 0; i < sourceSize; i++)
    {
        idx[i] = i;
    }

    qsort(idx, sourceSize, sizeof(int), cmp);

    int retval = 0;

    int maxVal = 100000;
    int* spatula = (int*)calloc(maxVal + 1, sizeof(int));

    int start = 0;

    while (start < sourceSize)
    {
        int root = roots[idx[start]];
        int end = start;

        while (end < sourceSize && roots[idx[end]] == root)
        {
            end++;
        }

        for (i = start; i < end; i++)
        {
            spatula[source[idx[i]]]++;
        }

        for (i = start; i < end; i++)
        {
            if (spatula[target[idx[i]]] > 0)
            {
                spatula[target[idx[i]]]--;
            }
            else
            {
                retval++;
            }
        }

        for (i = start; i < end; i++)
        {
            spatula[source[idx[i]]] = 0;
        }

        start = end;
    }

    free(parent);
    free(rank);
    free(roots);
    free(idx);
    free(spatula);

    return retval;
}