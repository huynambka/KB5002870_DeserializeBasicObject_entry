using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("91A69874-1837-4cba-8491-96D4776A950E")]
public class ExternalRoleMember : ICloneable
{
	private string identityProvider;

	private string id;

	private string name;

	[XmlElement(IsNullable = false)]
	public string IdentityProvider
	{
		get
		{
			return identityProvider;
		}
		set
		{
			identityProvider = Utils.Trim(value);
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine", IsNullable = false)]
	public string ID
	{
		get
		{
			return id;
		}
		set
		{
			id = Utils.Trim(value);
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine", IsNullable = false)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = Utils.Trim(value);
		}
	}

	private void CopyContentsTo(ExternalRoleMember obj)
	{
		obj.identityProvider = identityProvider;
		obj.id = id;
		obj.name = name;
	}

	public ExternalRoleMember()
	{
	}

	public ExternalRoleMember(string identityProvider, string id, string name)
	{
		this.identityProvider = Utils.Trim(identityProvider);
		this.id = Utils.Trim(id);
		this.name = Utils.Trim(name);
	}

	object ICloneable.Clone()
	{
		ExternalRoleMember externalRoleMember = new ExternalRoleMember();
		CopyContentsTo(externalRoleMember);
		return externalRoleMember;
	}

	public ExternalRoleMember CopyTo(ExternalRoleMember obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		CopyContentsTo(obj);
		return obj;
	}

	public ExternalRoleMember Clone()
	{
		ExternalRoleMember externalRoleMember = new ExternalRoleMember();
		CopyContentsTo(externalRoleMember);
		return externalRoleMember;
	}
}
