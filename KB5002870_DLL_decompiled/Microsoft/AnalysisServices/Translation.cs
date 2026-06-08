using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.TranslationDesigner, Microsoft.AnalysisServices.Design, PublicKeyToken=89845dcd8080cc91")]
[Guid("14E12A78-5BD7-41cd-815B-CC5826265866")]
public class Translation : ModelComponent, ICloneable
{
	internal const int DefaultLanguage = 0;

	private int language;

	private string caption;

	private string description;

	private string displayFolder;

	private string collectionCaption;

	protected internal override string KeyForCollection => Language.ToString(CultureInfo.InvariantCulture);

	[LocalizedDescription("PropertyDescription_Translation_Language")]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.LanguageIdTypeConverter, Microsoft.AnalysisServices.Design")]
	public int Language
	{
		get
		{
			return language;
		}
		set
		{
			if (value != language)
			{
				if (base.OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("Language", typeof(Translation).Name));
				}
				language = value;
			}
		}
	}

	[LocalizedDescription("PropertyDescription_Translation_Caption")]
	[XmlElement(IsNullable = false)]
	public string Caption
	{
		get
		{
			return caption;
		}
		set
		{
			caption = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_Translation_Description")]
	[XmlElement(IsNullable = false)]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Translation_DisplayFolder")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DisplayFolderConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			displayFolder = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public string CollectionCaption
	{
		get
		{
			return collectionCaption;
		}
		set
		{
			collectionCaption = value;
		}
	}

	protected internal override string FriendlyName
	{
		get
		{
			if (language <= 0)
			{
				return language.ToString(CultureInfo.InvariantCulture);
			}
			try
			{
				return CultureInfo.GetCultureInfo(language).DisplayName;
			}
			catch
			{
				return language.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Translation()
	{
	}

	public Translation(int language)
	{
		Language = language;
	}

	public Translation(int language, string caption)
	{
		Language = language;
		Caption = caption;
	}

	public Translation CopyTo(Translation obj)
	{
		CopyTo((ModelComponent)obj);
		obj.Language = Language;
		obj.Caption = Caption;
		obj.Description = Description;
		obj.DisplayFolder = DisplayFolder;
		obj.CollectionCaption = CollectionCaption;
		return obj;
	}

	public virtual Translation Clone()
	{
		return CopyTo(new Translation());
	}
}
