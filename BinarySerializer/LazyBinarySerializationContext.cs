using System;
using System.Reflection;
using BinarySerialization.Graph.ValueGraph;

namespace BinarySerialization
{
    /// <summary>
    ///     Used to represent context for the current serialization operation, such as the serialization ancestry.
    ///     Evaluates each property lazily without materializing intermediate ancestor Values during ancestry traversal.
    ///     <seealso cref="IBinarySerializable" />
    /// </summary>
    internal class LazyBinarySerializationContext : BinarySerializationContext
    {
        private readonly ValueNode _node;

        /// <summary>
        ///     Initializes a new instance of the BinarySerializationContext class backed directly by a ValueNode.
        /// </summary>
        public LazyBinarySerializationContext(ValueNode node)
        {
            _node = node;
        }

        /// <summary>
        ///     The value of the object being serialized.
        /// </summary>
        public override object Value => _node.Value;

        /// <summary>
        ///     The type of the parent.
        /// </summary>
        public override Type ParentType => _node.ContextParentNode?.TypeNode.Type;

        /// <summary>
        ///     The parent value in the object graph of the object being serialized.
        /// </summary>
        public override object ParentValue => _node.ContextParentNode?.Value;

        /// <summary>
        ///     The parent object serialization context.
        /// </summary>
        public override BinarySerializationContext ParentContext => _node.ContextParentContext;

        /// <summary>
        ///     The member info for the object being serialized.
        /// </summary>
        public override MemberInfo MemberInfo => _node.TypeNode.MemberInfo;

        /// <summary>
        ///     The parent value in the object graph of the object being serialized.
        /// </summary>
        [Obsolete("Use ParentValue")]
        public override object Parent => ParentValue;
    }
}