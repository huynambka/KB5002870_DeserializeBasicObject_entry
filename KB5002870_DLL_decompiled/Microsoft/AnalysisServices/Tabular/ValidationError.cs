using System;

namespace Microsoft.AnalysisServices.Tabular;

[Serializable]
public class ValidationError
{
	private string message;

	[NonSerialized]
	private MetadataObject source;

	public string Message
	{
		get
		{
			return message;
		}
		internal set
		{
			message = value;
		}
	}

	public MetadataObject Source
	{
		get
		{
			return source;
		}
		internal set
		{
			source = value;
		}
	}
}
