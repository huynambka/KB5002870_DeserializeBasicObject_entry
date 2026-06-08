using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("370355BF-7C27-49f8-9D89-4D2F9466D856")]
public sealed class ImpactDetail
{
	private IObjectReference objectReference;

	internal MajorObject obj;

	private ImpactAnalysisType impact;

	private string severity;

	private string faultCode;

	private string description;

	internal IObjectReference ObjectReference
	{
		get
		{
			return objectReference;
		}
		set
		{
			objectReference = value;
		}
	}

	public MajorObject Object => obj;

	public ImpactAnalysisType Impact
	{
		get
		{
			return impact;
		}
		set
		{
			impact = value;
		}
	}

	public string Severity
	{
		get
		{
			return severity;
		}
		set
		{
			severity = value;
		}
	}

	public string FaultCode
	{
		get
		{
			return faultCode;
		}
		set
		{
			faultCode = value;
		}
	}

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
}
