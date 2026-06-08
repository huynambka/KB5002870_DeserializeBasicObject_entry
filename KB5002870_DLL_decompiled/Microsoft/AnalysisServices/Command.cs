using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("F6506EF5-FBD7-4237-85D3-E3E66B1CAD9D")]
public sealed class Command : ICloneable
{
	private string text;

	private AnnotationCollection annotations = new AnnotationCollection();

	[XmlElement(IsNullable = false)]
	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem(typeof(Annotation))]
	[XmlArray]
	public AnnotationCollection Annotations => annotations;

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Command()
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_000b: Expected O, but got Unknown


	public Command(string text)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		Text = text;
	}

	public Command CopyTo(Command obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		obj.Text = Text;
		Annotations.CopyTo(obj.Annotations);
		return obj;
	}

	public Command Clone()
	{
		return CopyTo(new Command());
	}

	internal bool IsCompatible(ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		error = null;
		if ((int)modelType == 2 || compatibilityLevel == 0)
		{
			return true;
		}
		if (((int)modelType != 1 || compatibilityLevel < 1103) && Annotations != null && Annotations.Count > 0)
		{
			error = ValidationSR.MdxScript_AnnotationsNotallowedOnCommand;
			return false;
		}
		return true;
	}
}
