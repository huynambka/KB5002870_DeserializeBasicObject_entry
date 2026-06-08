using System.IO;
using System.Text;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class ParserUtils
{
	internal static Stream GetStream(IRecord record, int fieldPos, ITypeDescriptor fieldType, Encoding encoding)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((object)fieldType == (AbstractTypeDescriptor)(object)StreamType.Singleton)
		{
			return new SafeStream(((IStreamField)((IFieldTuple)record)[fieldPos]).Stream);
		}
		if ((object)fieldType == (AbstractTypeDescriptor)(object)BuiltInTypes.BlobType)
		{
			return ((IBlobField)((IFieldTuple)record)[fieldPos]).GetBinaryStream();
		}
		string text = (((object)fieldType == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType) ? ((IStringField)((IFieldTuple)record)[fieldPos]).StringValue : ((TextReader)(object)((IContentReaderCursorField)(ITextualField)((IFieldTuple)record)[fieldPos]).ContentReader).ReadToEnd());
		MemoryStream memoryStream = new MemoryStream();
		encoding = encoding ?? Encoding.UTF8;
		byte[] preamble = encoding.GetPreamble();
		memoryStream.Write(preamble, 0, preamble.Length);
		if (text != null)
		{
			byte[] bytes = encoding.GetBytes(text);
			memoryStream.Write(bytes, 0, bytes.Length);
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}
}
