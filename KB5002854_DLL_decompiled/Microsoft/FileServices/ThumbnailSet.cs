using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "thumbnailSet", RequiredRight = ResourceRight.None, ServerTypeId = "183CA570-5D59-444F-A6DB-A33617D7BF03", ClientLibraryTargets = ClientLibraryTargets.RESTful, EntityKeyPropertyNames = "Id", ExpandoFieldsPropertyName = "AvailableCustomSizes", GetExpandoFieldValueMethodName = "GetCustomThumbnail", ObjectUrlPathPropertyName = "UrlPath")]
internal sealed class ThumbnailSet : IEnumerable<Thumbnail>, IEnumerable
{
	private readonly FileSystemItem m_item;

	private readonly Lazy<Tuple<int, int>> m_originalDimensions;

	private Dictionary<string, ThumbnailDescriptor> m_requestedCustomThumbnails;

	private static readonly Guid SupportCustomThumbnailsInSelectKillSwitch = Guid.Parse("86a95caf-a918-4c61-95fe-8764fcf1724a");

	private static readonly Guid UseCommonCodeForCustomThumbnailKillSwitch = Guid.Parse("c2018264-87e8-4d11-9bff-25fa985340cb");

	public string[] AvailableCustomSizes => RequestedCustomThumbnails.Keys.ToArray();

	private Dictionary<string, ThumbnailDescriptor> RequestedCustomThumbnails
	{
		get
		{
			if (m_requestedCustomThumbnails == null)
			{
				m_requestedCustomThumbnails = new Dictionary<string, ThumbnailDescriptor>(StringComparer.OrdinalIgnoreCase);
				if (!FeatureHelper.Instance.IsKilled(SupportCustomThumbnailsInSelectKillSwitch, "20180212", "SupportCustomThumbnailsInSelectKillSwitch"))
				{
					RESTfulQuery initializedRelativeQuery = GetInitializedRelativeQuery();
					if (initializedRelativeQuery != null)
					{
						foreach (string key in initializedRelativeQuery.Select.Properties.Keys)
						{
							if (key != "id" && key != "large" && key != "medium" && key != "small")
							{
								m_requestedCustomThumbnails[key] = ThumbnailDescriptor.Parse(key);
							}
						}
					}
				}
			}
			return m_requestedCustomThumbnails;
		}
	}

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Id => "0";

	[ClientCallableProperty(Name = "large", RequiredRight = ResourceRight.None)]
	public Thumbnail Large => FileServiceHelper.GetThumbnail(800, 800, m_originalDimensions, m_item, "large");

	[ClientCallableProperty(Name = "medium", RequiredRight = ResourceRight.None)]
	public Thumbnail Medium => FileServiceHelper.GetThumbnail(176, 176, m_originalDimensions, m_item, "medium");

	[ClientCallableProperty(Name = "small", RequiredRight = ResourceRight.None)]
	public Thumbnail Small => FileServiceHelper.GetThumbnail(96, 96, m_originalDimensions, m_item, "small");

	internal Uri UrlPath
	{
		get
		{
			if (m_item.UrlPath == null)
			{
				return null;
			}
			return new Uri(SPUrlUtility.CombineUrl(new string[3]
			{
				m_item.UrlPath.ToString(),
				"thumbnails",
				Id
			}), UriKind.Relative);
		}
	}

	internal ThumbnailSet(FileSystemItem item, Lazy<Tuple<int, int>> originalDimensions)
	{
		m_item = item;
		m_originalDimensions = originalDimensions;
	}

	public IEnumerator<Thumbnail> GetEnumerator()
	{
		return Enumerable.Empty<Thumbnail>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "getCustomThumbnail", Internal = true, RequiredRight = ResourceRight.None)]
	internal Thumbnail GetCustomThumbnail(string size)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetCustomThumbnailMonitoringData.APIName, TaggingUtilities.ReserveTag(8987845u), TaggingUtilities.ReserveTag(8987846u), TaggingUtilities.ReserveTag(8987847u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (!FeatureHelper.Instance.IsKilled(UseCommonCodeForCustomThumbnailKillSwitch, "20180213", "UseCommonCodeForCustomThumbnailKillSwitch"))
			{
				if (!RequestedCustomThumbnails.TryGetValue(size, out var value))
				{
					value = ThumbnailDescriptor.Parse(size);
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return FileServiceHelper.GetThumbnail(value.Width, value.Height, m_originalDimensions, m_item, size);
			}
			ThumbnailDescriptor thumbnailDescriptor = ThumbnailDescriptor.Parse(size);
			int width = thumbnailDescriptor.Width;
			int height = thumbnailDescriptor.Height;
			PreviewImageResolution previewResolution = PreviewStreamConstants.GetBestResolution(thumbnailDescriptor.Width, thumbnailDescriptor.Height);
			Lazy<Tuple<int, int, PreviewImageResolution>> scaledDimenions = null;
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.MediaTAForThumbnail) && m_originalDimensions != null)
			{
				scaledDimenions = new Lazy<Tuple<int, int, PreviewImageResolution>>(delegate
				{
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0041: Unknown result type (might be due to invalid IL or missing references)
					int item = default(int);
					int item2 = default(int);
					PreviewGenerationUtils.GetPreviewDimensions(m_originalDimensions.Value.Item1, m_originalDimensions.Value.Item2, PreviewStreamConstants.GetPreviewMaxWidthFromResolution(previewResolution), ref item, ref item2);
					return Tuple.Create<int, int, PreviewImageResolution>(item, item2, previewResolution);
				});
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return new Thumbnail(width, height, scaledDimenions, m_item, "getCustomThumbnail('" + size + "')");
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetCustomThumbnailMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static RESTfulQuery GetInitializedRelativeQuery()
	{
		RESTfulQuery currentRelativeQuery = SPObjectFactory.Instance.CurrentRelativeQuery;
		if (currentRelativeQuery == null)
		{
			return null;
		}
		if (currentRelativeQuery.Select == null)
		{
			currentRelativeQuery.Select = new RestSelectExpandQuery();
		}
		if (currentRelativeQuery.Expand == null)
		{
			currentRelativeQuery.Expand = new RestSelectExpandQuery();
		}
		return currentRelativeQuery;
	}
}
