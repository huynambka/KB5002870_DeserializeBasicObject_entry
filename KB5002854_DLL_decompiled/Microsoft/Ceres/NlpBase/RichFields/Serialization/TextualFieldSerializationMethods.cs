using System;
using System.IO;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing.RecordSerializer.Binary;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.Textual;

namespace Microsoft.Ceres.NlpBase.RichFields.Serialization;

public class TextualFieldSerializationMethods : IBinarySerializationHandler
{
	public Type FieldType => typeof(TextualType);

	public Func<IField, ITypeDescriptor, IBinarySerializer, int> SizeComputer => SizeComputerDelegate;

	public Action<IField, ITypeDescriptor, BinaryWriter, IBinarySerializer> Serializer => BinarySerializer;

	public Action<BinaryReader, IUpdateableField, ITypeDescriptor, IBinaryDeserializer> Deserializer => BinaryDeserializer;

	public Action<IField, ITypeDescriptor, DataBuffer, IBinarySerializer> DataBufferSerializer => DataBufferSerializerDelegate;

	public Action<DataBuffer, IUpdateableField, ITypeDescriptor, IBinaryDeserializer> DataBufferDeserializer => DataBufferDeserializerDelegate;

	private static int SizeComputerDelegate(IField field, ITypeDescriptor typeDescriptor, IBinarySerializer serializer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return 1 + ((ITextualSerializers)field).SizeComputer();
	}

	public static void BinarySerializer(IField field, ITypeDescriptor descriptor, BinaryWriter writer, IBinarySerializer serializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ITextualSerializers)field).Serializer(writer);
	}

	public static void BinaryDeserializer(BinaryReader reader, IField field, ITypeDescriptor descriptor, IBinaryDeserializer deserializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ITextualSerializers)field).Deserializer(reader);
	}

	public static void DataBufferSerializerDelegate(IField field, ITypeDescriptor descriptor, DataBuffer buffer, IBinarySerializer serializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ITextualSerializers)field).Serializer(buffer);
	}

	public static void DataBufferDeserializerDelegate(DataBuffer buffer, IField field, ITypeDescriptor descriptor, IBinaryDeserializer deserializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ITextualSerializers)field).Deserializer(buffer);
	}
}
