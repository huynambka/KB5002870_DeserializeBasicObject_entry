using System;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class LinkRow : DependencyExternalData, IDependency, ICloneable, ILinkData
{
	private short _linkLagFormat;

	private int _linkLag;

	private bool _initializedForScheduling;

	public Guid linkGuid
	{
		get
		{
			return ((DependencyExternalData)this).Guid;
		}
		set
		{
			((DependencyExternalData)this).Guid = value;
		}
	}

	public Guid predecessorTaskGuid
	{
		get
		{
			return ((DependencyExternalData)this).PredecessorTaskGuid;
		}
		set
		{
			((DependencyExternalData)this).PredecessorTaskGuid = value;
		}
	}

	public Guid successorTaskGuid
	{
		get
		{
			return ((DependencyExternalData)this).TaskGuid;
		}
		set
		{
			((DependencyExternalData)this).TaskGuid = value;
		}
	}

	public short linkType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return (short)((DependencyExternalData)this).Type;
		}
		set
		{
			((DependencyExternalData)this).Type = (DependencyType)value;
		}
	}

	public int linkLag
	{
		get
		{
			return _linkLag;
		}
		set
		{
			_linkLag = value;
			_initializedForScheduling = false;
		}
	}

	public short linkLagFormat
	{
		get
		{
			return _linkLagFormat;
		}
		set
		{
			_linkLagFormat = value;
			_initializedForScheduling = false;
		}
	}

	internal bool InitializedForScheduling
	{
		get
		{
			return _initializedForScheduling;
		}
		set
		{
			_initializedForScheduling = value;
		}
	}

	internal LinkRow()
	{
	}

	internal void InitializeForScheduling(RelTime predecessorTaskDuration)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!_initializedForScheduling)
		{
			LagType leadLagType = default(LagType);
			RelTime leadLagTime = default(RelTime);
			WebProjDataReader.ConvertWinProjLagType((int)_linkLagFormat, _linkLag, predecessorTaskDuration, ref leadLagType, ref leadLagTime);
			((DependencyExternalData)this).LeadLagType = leadLagType;
			((DependencyExternalData)this).LeadLagTime = leadLagTime;
			_initializedForScheduling = true;
		}
	}
}
