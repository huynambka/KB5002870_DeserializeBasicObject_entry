using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.ProactiveCachingDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("7899B101-7D9A-4f07-8B91-754F592A27DF")]
[TypeConverter("Microsoft.AnalysisServices.Design.ProactiveCachingTypeConverter, Microsoft.AnalysisServices.Design")]
public sealed class ProactiveCaching : Component, ICloneable
{
	private TimeSpan silenceInterval = Defaults.ProactiveCaching_SilenceInterval;

	private TimeSpan latency = Defaults.ProactiveCaching_Latency;

	private TimeSpan silenceOverrideInterval = Defaults.ProactiveCaching_SilenceOverrideInterval;

	private TimeSpan forceRebuildInterval = Defaults.ProactiveCaching_ForceRebuildInterval;

	private bool enabled;

	private ProactiveCachingOnlineMode onlineMode;

	private ProactiveCachingAggregationStorage aggregationStorage;

	private ProactiveCachingBinding source;

	[LocalizedDescription("PropertyDescription_ProactiveCaching_SilenceInterval")]
	[RefreshProperties(RefreshProperties.All)]
	public TimeSpan SilenceInterval
	{
		get
		{
			return silenceInterval;
		}
		set
		{
			silenceInterval = value;
		}
	}

	[LocalizedDescription("PropertyDescription_ProactiveCaching_Latency")]
	[RefreshProperties(RefreshProperties.All)]
	public TimeSpan Latency
	{
		get
		{
			return latency;
		}
		set
		{
			latency = value;
		}
	}

	[LocalizedDescription("PropertyDescription_ProactiveCaching_SilenceOverrideInterval")]
	[RefreshProperties(RefreshProperties.All)]
	public TimeSpan SilenceOverrideInterval
	{
		get
		{
			return silenceOverrideInterval;
		}
		set
		{
			silenceOverrideInterval = value;
		}
	}

	[LocalizedDescription("PropertyDescription_ProactiveCaching_ForceRebuildInterval")]
	[RefreshProperties(RefreshProperties.All)]
	public TimeSpan ForceRebuildInterval
	{
		get
		{
			return forceRebuildInterval;
		}
		set
		{
			forceRebuildInterval = value;
		}
	}

	[DefaultValue(false)]
	[LocalizedDescription("PropertyDescription_ProactiveCaching_Enabled")]
	[RefreshProperties(RefreshProperties.All)]
	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
		}
	}

	[DefaultValue(ProactiveCachingOnlineMode.Immediate)]
	[LocalizedDescription("PropertyDescription_ProactiveCaching_OnlineMode")]
	public ProactiveCachingOnlineMode OnlineMode
	{
		get
		{
			return onlineMode;
		}
		set
		{
			onlineMode = value;
		}
	}

	[DefaultValue(ProactiveCachingAggregationStorage.Regular)]
	[LocalizedDescription("PropertyDescription_ProactiveCaching_AggregationStorage")]
	public ProactiveCachingAggregationStorage AggregationStorage
	{
		get
		{
			return aggregationStorage;
		}
		set
		{
			aggregationStorage = value;
		}
	}

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public ProactiveCachingBinding Source
	{
		get
		{
			return source;
		}
		set
		{
			source = (ProactiveCachingBinding)Binding.ChangeValue(this, source, value);
		}
	}

	internal bool HasPollingQueryWithNoProcessingQuery
	{
		get
		{
			if (source is ProactiveCachingQueryBinding)
			{
				return true;
			}
			if (!(source is ProactiveCachingIncrementalProcessingBinding proactiveCachingIncrementalProcessingBinding))
			{
				return false;
			}
			foreach (IncrementalProcessingNotification item in (IEnumerable)proactiveCachingIncrementalProcessingBinding.IncrementalProcessingNotifications)
			{
				if (!string.IsNullOrEmpty(item.Query) && string.IsNullOrEmpty(item.ProcessingQuery))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal static ProactiveCaching ChangeValue(ModelComponent obj, ProactiveCaching oldValue, ProactiveCaching newValue)
	{
		if (oldValue != newValue)
		{
			IContainer container = ((Component)(object)obj).Container;
			if (container != null)
			{
				if (oldValue != null)
				{
					if (oldValue.source != null)
					{
						container.Remove(oldValue.source);
					}
					container.Remove(oldValue);
				}
				if (newValue != null)
				{
					container.Add(newValue);
					if (newValue.source != null)
					{
						container.Add(newValue.source);
					}
				}
			}
		}
		return newValue;
	}

	object ICloneable.Clone()
	{
		return CopyTo(new ProactiveCaching());
	}

	public ProactiveCaching CopyTo(ProactiveCaching obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.SilenceInterval = SilenceInterval;
		obj.Latency = Latency;
		obj.SilenceOverrideInterval = SilenceOverrideInterval;
		obj.ForceRebuildInterval = ForceRebuildInterval;
		obj.Enabled = Enabled;
		obj.OnlineMode = OnlineMode;
		obj.AggregationStorage = AggregationStorage;
		obj.Source = ((source == null) ? null : ((ProactiveCachingBinding)source.Clone()));
		return obj;
	}

	public ProactiveCaching Clone()
	{
		return CopyTo(new ProactiveCaching());
	}
}
