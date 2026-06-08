using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "02D74D6C-009E-4B09-812B-B4848F89E985")]
public abstract class TaskLink : PJClientCallable
{
	private Lazy<Uri> _urlPath;

	internal TaskLinkCollection Collection { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	internal ProjectDataSet.DependencyRow DependencyRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.ProjectEntity.Id, base.ClientId);

	internal string ObjectVersion => Collection.ProjectEntity.ObjectVersion;

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	protected DependencyType DependencyTypeImpl
	{
		get
		{
			if (DependencyRow.IsLINK_TYPENull())
			{
				return (DependencyType)1;
			}
			return (DependencyType)DependencyRow.LINK_TYPE;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected I4, but got Unknown
			DependencyRow.LINK_TYPE = (int)value;
		}
	}

	protected override DurationFormatType DurFmt
	{
		get
		{
			if (!DependencyRow.IsLINK_LAG_FMTNull())
			{
				return (DurationFormatType)DependencyRow.LINK_LAG_FMT;
			}
			return base.DurFmt;
		}
	}

	protected string LinkLagDurationImpl
	{
		get
		{
			if (DependencyRow.IsLINK_LAGNull())
			{
				return null;
			}
			return FormatDuration(CreateDuration(DependencyRow.LINK_LAG, clearEstimated: true));
		}
		set
		{
			if (value == null)
			{
				DependencyRow.SetLINK_LAGNull();
				return;
			}
			if (TryParseDuration(value, out var duration))
			{
				DependencyRow.LINK_LAG = duration.Value;
				DependencyRow.LINK_LAG_FMT = (byte)duration.Format;
				return;
			}
			throw new PJClientCallableException(PSErrorID.TaskLinkLagInvalid);
		}
	}

	protected TaskLink()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		Collection.ProjectEntity.OverrideCurrency(converter);
	}
}
