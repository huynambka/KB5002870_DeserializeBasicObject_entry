using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

public class FirstClassElementBridge : FirstClassElement, IDiffable, ICloneable
{
	private FirstClassElement firstClassElement;

	private Element element;

	public override string Folder
	{
		get
		{
			return firstClassElement.Folder;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override string CreatedBy
	{
		get
		{
			return firstClassElement.CreatedBy;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override DateTime CreatedDate
	{
		get
		{
			return firstClassElement.CreatedDate;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override ElementVersion Version
	{
		get
		{
			return firstClassElement.Version;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		throw new NotSupportedException();
	}

	public FirstClassElementBridge(FirstClassElement firstClassElement, Element element)
	{
		this.firstClassElement = firstClassElement;
		this.element = element;
	}

	public override object Clone()
	{
		throw new NotSupportedException();
	}

	public override void CopyFrom(Element elementToCopy)
	{
		throw new NotSupportedException();
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is FirstClassElementBridge))
		{
			throw new NotSupportedException();
		}
		return element.Diff(((FirstClassElementBridge)oldValue).element);
	}
}
