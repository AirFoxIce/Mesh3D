namespace Mesh3D.Core.Meshes
{
    public class FaceSide
    {
        public int StartId { get; }
        public int EndId { get; }

        public FaceSide(int startId, int endId)
        {
            StartId = startId;
            EndId = endId;
        }

        public bool SameAs(FaceSide other)
        {
            if (other == null)
                return false;

            bool direct = StartId == other.StartId && EndId == other.EndId;
            bool reverse = StartId == other.EndId && EndId == other.StartId;

            return direct || reverse;
        }
    }
}