using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DefaultDimensionSetting : Dimension, IDiffable
{
	private bool isVisible = true;

	private bool showAsSlider;

	private MemberCollection members = new MemberCollection();

	[XmlAttribute]
	public bool IsVisible
	{
		get
		{
			return isVisible;
		}
		set
		{
			isVisible = value;
		}
	}

	[XmlAttribute]
	public bool ShowAsSlider
	{
		get
		{
			return showAsSlider;
		}
		set
		{
			showAsSlider = value;
		}
	}

	[XmlElement]
	public MemberCollection Members
	{
		get
		{
			return members;
		}
		set
		{
			members = value;
		}
	}

	public DefaultDimensionSetting()
	{
	}

	public DefaultDimensionSetting(DefaultDimensionSetting template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		isVisible = template.isVisible;
		Members = template.Members.Clone() as MemberCollection;
		showAsSlider = template.showAsSlider;
	}

	public DefaultDimensionSetting(Dimension template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new DefaultDimensionSetting(this);
	}

	public override void Validate()
	{
		base.Validate();
		foreach (Member member in Members)
		{
			member.Validate();
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DefaultDimensionSetting defaultDimensionSetting))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		diffCollection.AddRange(Members.Diff(defaultDimensionSetting.Members));
		string format = Helper.GetString("DefaultDimensionSetting_ForProperty", Helper.GetCurrentUICulture());
		if (defaultDimensionSetting.IsVisible != IsVisible)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.DisplayName,
				Helper.GetString("DefaultDimensionSetting_IsVisible", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(defaultDimensionSetting.IsVisible), Helper.BoolToString(IsVisible)));
		}
		if (defaultDimensionSetting.ShowAsSlider != ShowAsSlider)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, format, new object[2]
			{
				base.DisplayName,
				Helper.GetString("DefaultDimensionSetting_ShowasSlider", Helper.GetCurrentUICulture())
			}), Helper.BoolToString(defaultDimensionSetting.ShowAsSlider), Helper.BoolToString(ShowAsSlider)));
		}
		return diffCollection;
	}
}
