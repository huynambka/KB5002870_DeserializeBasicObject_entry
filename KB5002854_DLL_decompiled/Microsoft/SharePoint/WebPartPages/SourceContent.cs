using System.IO;
using System.Text;

namespace Microsoft.SharePoint.WebPartPages;

internal class SourceContent
{
	private string _sourceType;

	private string _assemblyName;

	private string _namespace;

	private string _tagPrefix;

	private string _source;

	public string SrcType
	{
		get
		{
			return _sourceType;
		}
		set
		{
			_sourceType = value;
		}
	}

	public string AssemblyName
	{
		get
		{
			return _assemblyName;
		}
		set
		{
			_assemblyName = value;
		}
	}

	public string Namespace
	{
		get
		{
			return _namespace;
		}
		set
		{
			_namespace = value;
		}
	}

	public string TagPrefix
	{
		get
		{
			return _tagPrefix;
		}
		set
		{
			_tagPrefix = value;
		}
	}

	public string Source
	{
		get
		{
			return _source;
		}
		set
		{
			_source = value;
		}
	}

	public static SourceContent GetContentFromSource(StringReader stringReader)
	{
		SourceContent sourceContent = new SourceContent();
		sourceContent.SrcType = stringReader.ReadLine();
		if (sourceContent.SrcType == "TAG" || sourceContent.SrcType == "TAG2" || sourceContent.SrcType == "VSMARKUP")
		{
			sourceContent.AssemblyName = stringReader.ReadLine();
			sourceContent.Namespace = stringReader.ReadLine();
			if (sourceContent.SrcType != "TAG")
			{
				sourceContent.TagPrefix = stringReader.ReadLine();
			}
			sourceContent.Source = stringReader.ReadToEnd().Trim();
		}
		else if (sourceContent.SrcType == "DWP")
		{
			sourceContent.Source = stringReader.ReadToEnd().Trim();
		}
		else if (sourceContent.SrcType == "BADMARKUP")
		{
			sourceContent.Source = stringReader.ReadToEnd().Trim();
		}
		return sourceContent;
	}

	public string GetPreamble()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(SrcType);
		if (SrcType == "TAG" || SrcType == "TAG2" || SrcType == "VSMARKUP")
		{
			stringBuilder.AppendLine((AssemblyName == null) ? string.Empty : AssemblyName);
			stringBuilder.AppendLine((Namespace == null) ? string.Empty : Namespace);
			if (SrcType != "TAG")
			{
				stringBuilder.AppendLine((TagPrefix == null) ? string.Empty : TagPrefix);
			}
		}
		return stringBuilder.ToString();
	}
}
