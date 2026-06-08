using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

[DataContract]
[Serializable]
public class FileFormatInfo
{
	[DataMember]
	public string Id { get; private set; }

	[DataMember]
	public string Name { get; private set; }

	[DataMember]
	public string Mime { get; private set; }

	[DataMember]
	public string Extension { get; private set; }

	[DataMember]
	public string DocumentClass { get; private set; }

	[DataMember]
	public bool IsFormatUserDefined { get; private set; }

	[DataMember]
	public string FormatHandler { get; private set; }

	[DataMember]
	public bool IsBindUserDefined { get; private set; }

	[DataMember]
	public bool Enabled { get; set; }

	internal FileFormatInfo(string id, string name, string mime, string extension, DocumentClass docClass, bool formatUserDefined, string formatHandler, bool bindUserDefined, bool enabled)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Name = name;
		Mime = mime;
		Extension = extension;
		DocumentClass = ((object)docClass).ToString();
		FormatHandler = formatHandler;
		IsFormatUserDefined = formatUserDefined;
		IsBindUserDefined = bindUserDefined;
		Enabled = enabled;
	}
}
