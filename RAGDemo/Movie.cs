using Microsoft.Extensions.VectorData;

namespace RAGDemo
{
    public class Movie
    {
        [VectorStoreKey]
        public int Key { get; set; }
        [VectorStoreData]
        public string Title { get; set; }=string.Empty;
        [VectorStoreData]
        public string Description { get; set; }=string.Empty;
        [VectorStoreVector(384,DistanceFunction = DistanceFunction.CosineDistance)]
        public ReadOnlyMemory<float> Vector { get; set; }
    }
}
