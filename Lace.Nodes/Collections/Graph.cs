using Lace.Nodes.Model;
using Lace.Nodes.Model.Connections;

namespace Lace.Nodes.Collections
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
