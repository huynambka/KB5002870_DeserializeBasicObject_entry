using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal sealed class BinaryArtifactData
{
	private readonly string mimeType;

	private readonly byte[] blob;

	public string MimeType => mimeType;

	public byte[] Blob => blob;

	public BinaryArtifactData(string mimeType, byte[] blob)
	{
		this.mimeType = mimeType;
		this.blob = blob;
	}

	public static void AddArtifactsTo(IList<BinaryArtifactData> artifacts, IUpdateableListField artifactListField)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		if (!(artifactListField is IUpdateableListField<List<KeyValuePair<FieldOccurrence, IField>>> val))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15))
			{
				ULS.SendTraceTag(4297730u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "Artifacts list field doesn't have an expected type but is of type: '{0}'", new object[1] { (artifactListField == null) ? "NULL" : ((object)artifactListField).GetType().Name });
			}
			return;
		}
		foreach (BinaryArtifactData artifact in artifacts)
		{
			IUpdateableBlobField val2 = (IUpdateableBlobField)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.BlobType).CreateField();
			IUpdateableStringField val3 = (IUpdateableStringField)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.StringType).CreateField();
			((IUpdateableField)val2).Value = artifact.Blob;
			((IUpdateableField)val3).Value = artifact.MimeType;
			List<KeyValuePair<FieldOccurrence, IField>> list = new List<KeyValuePair<FieldOccurrence, IField>>(2);
			list.Add(new KeyValuePair<FieldOccurrence, IField>(new FieldOccurrence("mimeType", (ITypeDescriptor)(object)BuiltInTypes.StringType, 0), (IField)(object)val3));
			list.Add(new KeyValuePair<FieldOccurrence, IField>(new FieldOccurrence("blob", (ITypeDescriptor)(object)BuiltInTypes.BlobType, 1), (IField)(object)val2));
			val.Add(list);
		}
	}
}
