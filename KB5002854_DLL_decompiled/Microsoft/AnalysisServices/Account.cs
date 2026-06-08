using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("B1BDF6CB-FA26-4991-8417-E1571977DDD7")]
public sealed class Account : ModelComponent, ICloneable
{
	private string accountType;

	private AggregationFunction aggregationFunction;

	private StringCollection aliases = new StringCollection();

	protected internal override string KeyForCollection => AccountType;

	public string AccountType
	{
		get
		{
			return accountType;
		}
		set
		{
			if (value != accountType)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AccountType", typeof(Account).Name));
				}
				accountType = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(AggregationFunction.Sum)]
	public AggregationFunction AggregationFunction
	{
		get
		{
			return aggregationFunction;
		}
		set
		{
			if (value == AggregationFunction.ByAccount)
			{
				throw new ArgumentException(SR.InvalidPropertyValue("AggregationFunction", AggregationFunction.ByAccount.ToString(), typeof(Account).Name));
			}
			aggregationFunction = value;
		}
	}

	[XmlArrayItem("Alias")]
	[XmlArray]
	public StringCollection Aliases => aliases;

	protected internal override string FriendlyName => accountType;

	internal Database ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentOrNull => (Database)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Database Parent => ParentOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	object ICloneable.Clone()
	{
		return CopyTo(new Account());
	}

	public Account()
	{
	}

	public Account(string accountType)
	{
		AccountType = accountType;
	}

	public Account Clone()
	{
		return CopyTo(new Account());
	}

	public Account CopyTo(Account obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AccountType = AccountType;
		obj.AggregationFunction = AggregationFunction;
		Utils.Copy(Aliases, obj.Aliases);
		return obj;
	}
}
