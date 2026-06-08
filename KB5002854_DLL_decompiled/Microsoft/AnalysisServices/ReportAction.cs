using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("3EE90591-A750-42df-92FE-4A3C4E3B011A")]
public sealed class ReportAction : Action
{
	private string reportServer;

	private string path;

	private ReportParameterCollection reportParameters = new ReportParameterCollection();

	private ReportParameterCollection reportFormatParameters = new ReportParameterCollection();

	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_ReportAction_ReportServer")]
	[XmlElement(IsNullable = false)]
	public string ReportServer
	{
		get
		{
			Cube parent = base.Parent;
			if (parent == null)
			{
				return reportServer;
			}
			return (string)((MajorObject)parent).GetConfigurationValue("ReportActionServers", new string[2]
			{
				((NamedComponent)parent).ID,
				((NamedComponent)this).ID
			}, (object)reportServer);
		}
		set
		{
			string text = Utils.Trim(value);
			Cube parent = base.Parent;
			if (parent != null)
			{
				((MajorObject)parent).SetConfigurationValue("ReportActionServers", new string[2]
				{
					((NamedComponent)parent).ID,
					((NamedComponent)this).ID
				}, (object)text);
			}
			reportServer = text;
		}
	}

	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_ReportAction_Path")]
	[XmlElement(IsNullable = false)]
	public string Path
	{
		get
		{
			Cube parent = base.Parent;
			if (parent == null)
			{
				return path;
			}
			return (string)((MajorObject)parent).GetConfigurationValue("ReportActionPaths", new string[2]
			{
				((NamedComponent)parent).ID,
				((NamedComponent)this).ID
			}, (object)path);
		}
		set
		{
			string text = Utils.Trim(value);
			Cube parent = base.Parent;
			if (parent != null)
			{
				((MajorObject)parent).SetConfigurationValue("ReportActionPaths", new string[2]
				{
					((NamedComponent)parent).ID,
					((NamedComponent)this).ID
				}, (object)text);
			}
			path = text;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("ReportParameter", typeof(ReportParameter))]
	[XmlArray]
	public ReportParameterCollection ReportParameters => reportParameters;

	[Browsable(false)]
	[XmlArrayItem("ReportFormatParameter", typeof(ReportParameter))]
	[XmlArray]
	public ReportParameterCollection ReportFormatParameters => reportFormatParameters;

	public ReportAction()
	{
	}

	public ReportAction(string name, string id)
		: base(name, id)
	{
	}

	public override Action Clone()
	{
		return CopyTo(new ReportAction());
	}

	public ReportAction CopyTo(ReportAction obj)
	{
		CopyTo((Action)obj);
		obj.ReportServer = ReportServer;
		obj.Path = Path;
		ReportParameters.CopyTo(obj.ReportParameters);
		ReportFormatParameters.CopyTo(obj.ReportFormatParameters);
		return obj;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
