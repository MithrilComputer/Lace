using LinkLynx.Nodes.Model;
using LinkLynx.Nodes.Model.Connections;

namespace LinkLynx.Nodes.Collections
{
    public class Graph
    {
        private readonly List<Node> nodes;
        private readonly  List<Edge> edges;

        private readonly Dictionary<(int NodeId, string PortId), List<Edge>> outgoingEdges;

        public Graph()
        {
            nodes = new();
            edges = new();
            outgoingEdges = new();
        }


    }
}
