using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Editor("Microsoft.AnalysisServices.Design.ErrorConfigurationPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
[Guid("DFC2EFB6-E3D4-4A77-9776-932EA64DA506")]
[TypeConverter("Microsoft.AnalysisServices.Design.ErrorConfigurationTypeConverter, Microsoft.AnalysisServices.Design")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class ErrorConfiguration : Component
{
	internal MajorObject parent;

	private long keyErrorLimit;

	private string keyErrorLogFile;

	private KeyErrorAction keyErrorAction;

	private KeyErrorLimitAction keyErrorLimitAction;

	private ErrorOption keyNotFound = ErrorOption.ReportAndContinue;

	private ErrorOption keyDuplicate;

	private ErrorOption nullKeyConvertedToUnknown;

	private ErrorOption nullKeyNotAllowed = ErrorOption.ReportAndContinue;

	private ErrorOption calculationError;

	[DefaultValue(0L)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_KeyErrorLimit")]
	[NotifyParentProperty(true)]
	public long KeyErrorLimit
	{
		get
		{
			return keyErrorLimit;
		}
		set
		{
			keyErrorLimit = value;
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.LogFileUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_KeyErrorLogFile")]
	[TypeConverter("Microsoft.AnalysisServices.Design.LogFileUITypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string KeyErrorLogFile
	{
		get
		{
			if (parent != null)
			{
				return (string)parent.GetErrorConfigurationValue(this, keyErrorLogFile);
			}
			return keyErrorLogFile;
		}
		set
		{
			Utils.CheckValidPath(value);
			if (parent != null)
			{
				parent.SetErrorConfigurationValue(this, value);
			}
			keyErrorLogFile = value;
		}
	}

	[DefaultValue(KeyErrorAction.ConvertToUnknown)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_KeyErrorAction")]
	[NotifyParentProperty(true)]
	public KeyErrorAction KeyErrorAction
	{
		get
		{
			return keyErrorAction;
		}
		set
		{
			keyErrorAction = value;
		}
	}

	[DefaultValue(KeyErrorLimitAction.StopProcessing)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_KeyErrorLimitAction")]
	[NotifyParentProperty(true)]
	public KeyErrorLimitAction KeyErrorLimitAction
	{
		get
		{
			return keyErrorLimitAction;
		}
		set
		{
			keyErrorLimitAction = value;
		}
	}

	[DefaultValue(ErrorOption.ReportAndContinue)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_KeyNotFound")]
	[NotifyParentProperty(true)]
	public ErrorOption KeyNotFound
	{
		get
		{
			return keyNotFound;
		}
		set
		{
			keyNotFound = value;
		}
	}

	[DefaultValue(ErrorOption.IgnoreError)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_KeyDuplicate")]
	[NotifyParentProperty(true)]
	public ErrorOption KeyDuplicate
	{
		get
		{
			return keyDuplicate;
		}
		set
		{
			keyDuplicate = value;
		}
	}

	[DefaultValue(ErrorOption.IgnoreError)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_NullKeyConvertedToUnknown")]
	[NotifyParentProperty(true)]
	public ErrorOption NullKeyConvertedToUnknown
	{
		get
		{
			return nullKeyConvertedToUnknown;
		}
		set
		{
			nullKeyConvertedToUnknown = value;
		}
	}

	[DefaultValue(ErrorOption.ReportAndContinue)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_NullKeyNotAllowed")]
	[NotifyParentProperty(true)]
	public ErrorOption NullKeyNotAllowed
	{
		get
		{
			return nullKeyNotAllowed;
		}
		set
		{
			nullKeyNotAllowed = value;
		}
	}

	[DefaultValue(ErrorOption.IgnoreError)]
	[LocalizedDescription("PropertyDescription_ErrorConfiguration_CalculationError")]
	[NotifyParentProperty(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200")]
	public ErrorOption CalculationError
	{
		get
		{
			return calculationError;
		}
		set
		{
			calculationError = value;
		}
	}

	public ErrorConfiguration()
	{
	}

	public ErrorConfiguration(string keyErrorLogFile)
	{
		KeyErrorLogFile = keyErrorLogFile;
	}

	public ErrorConfiguration(string keyErrorLogFile, long keyErrorLimit)
	{
		KeyErrorLogFile = keyErrorLogFile;
		KeyErrorLimit = keyErrorLimit;
	}

	public ErrorConfiguration CopyTo(ErrorConfiguration obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		obj.KeyErrorLimit = KeyErrorLimit;
		obj.KeyErrorLogFile = keyErrorLogFile;
		obj.KeyErrorAction = KeyErrorAction;
		obj.KeyErrorLimitAction = KeyErrorLimitAction;
		obj.KeyNotFound = KeyNotFound;
		obj.KeyDuplicate = KeyDuplicate;
		obj.NullKeyConvertedToUnknown = NullKeyConvertedToUnknown;
		obj.NullKeyNotAllowed = NullKeyNotAllowed;
		obj.CalculationError = CalculationError;
		return obj;
	}

	public ErrorConfiguration Clone()
	{
		return CopyTo(new ErrorConfiguration());
	}
}
