using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Hosting;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MajorObjectDesigner, Microsoft.AnalysisServices.Design, PublicKeyToken=89845dcd8080cc91")]
[Guid("92668AA5-FE9A-49ea-BE65-45F19305EDC5")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
public abstract class MajorObject : NamedComponent, IDeserializationStartCallback, IDeserializationCallback
{
	internal const bool AnalyzeImpactOnlyDefault = false;

	internal MajorObjectBody body;

	internal MajorObjectState internalState;

	private DateTime createdTimestamp = DateTime.MinValue;

	private DateTime lastSchemaUpdate = DateTime.MinValue;

	[Browsable(false)]
	[XmlIgnore]
	internal MajorObjectBody Body
	{
		get
		{
			if (body != null)
			{
				return body;
			}
			if (InternalState == MajorObjectState.Loading)
			{
				((IMajorObject)this).CreateBody();
			}
			else
			{
				Server parentServer = ((IMajorObject)this).ParentServer;
				if (parentServer == null)
				{
					((IMajorObject)this).CreateBody();
				}
				else if (!parentServer.Connected)
				{
					((IMajorObject)this).CreateBody();
				}
				else
				{
					Refresh();
				}
			}
			return body;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public bool IsLoaded => null != body;

	[Browsable(false)]
	[XmlIgnore]
	internal MajorObjectState InternalState
	{
		get
		{
			if (internalState == MajorObjectState.Loading)
			{
				return MajorObjectState.Loading;
			}
			if (base.Parent is MajorObject majorObject)
			{
				return majorObject.InternalState;
			}
			return MajorObjectState.Ready;
		}
	}

	[Browsable(false)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	public DateTime CreatedTimestamp
	{
		get
		{
			return createdTimestamp;
		}
		set
		{
			createdTimestamp = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MajorObject_LastSchemaUpdate")]
	[ReadOnly(true)]
	public DateTime LastSchemaUpdate
	{
		get
		{
			return lastSchemaUpdate;
		}
		set
		{
			lastSchemaUpdate = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public override string Description
	{
		get
		{
			CheckBody();
			return base.Description;
		}
		set
		{
			CheckBody();
			base.Description = value;
		}
	}

	[Browsable(false)]
	[XmlArray(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public override AnnotationCollection Annotations
	{
		get
		{
			CheckBody();
			return base.Annotations;
		}
	}

	void IDeserializationStartCallback.OnDeserializationBegin(object sender)
	{
		internalState = MajorObjectState.Loading;
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
		internalState = MajorObjectState.Ready;
		AfterInsert(((IList)base.OwningCollection)?.IndexOf((object)this) ?? (-1));
	}

	protected MajorObject()
	{
	}

	protected MajorObject(string name)
		: base(name)
	{
	}

	protected MajorObject(string name, string id)
		: base(name, id)
	{
	}

	internal virtual void OnBeforeRefresh(bool full = false, RefreshType? refreshType = null)
	{
	}

	internal virtual void OnAfterRefresh(bool full = false, RefreshType? refreshType = null)
	{
	}

	public void Refresh()
	{
		OnBeforeRefresh();
		Server.SendRefresh(this as IMajorObject, ObjectExpansion.Partial);
		OnAfterRefresh();
	}

	internal void Refresh(ObjectExpansion expansion)
	{
		OnBeforeRefresh(expansion == ObjectExpansion.Full);
		Server.SendRefresh(this as IMajorObject, expansion);
		OnAfterRefresh(expansion == ObjectExpansion.Full);
	}

	public void Refresh(bool full)
	{
		OnBeforeRefresh(full);
		Server.SendRefresh(this as IMajorObject, (!full) ? ObjectExpansion.Partial : ObjectExpansion.Full);
		OnAfterRefresh(full);
	}

	public void Refresh(bool full, RefreshType type)
	{
		OnBeforeRefresh(full, type);
		if (full)
		{
			if (type == RefreshType.LoadedObjectsOnly && IsLoaded)
			{
				Server.SendRefresh(this as IMajorObject, ObjectExpansion.Partial);
				RefreshMajorChildren(RefreshType.LoadedObjectsOnly);
			}
			else if (type == RefreshType.UnloadedObjectsOnly)
			{
				if (!IsLoaded)
				{
					Server.SendRefresh(this as IMajorObject, ObjectExpansion.Full);
				}
				else
				{
					RefreshMajorChildren(RefreshType.UnloadedObjectsOnly);
				}
			}
		}
		else if (type == RefreshType.LoadedObjectsOnly && IsLoaded)
		{
			Server.SendRefresh(this as IMajorObject, ObjectExpansion.Partial);
		}
		else if (type == RefreshType.UnloadedObjectsOnly && !IsLoaded)
		{
			Server.SendRefresh(this as IMajorObject, ObjectExpansion.Partial);
		}
		OnAfterRefresh(full, type);
	}

	internal virtual void RefreshMajorChildren(RefreshType type)
	{
	}

	internal virtual void OnAfterUpdate(UpdateOptions options)
	{
	}

	public void Update()
	{
		Update(UpdateOptions.Default, UpdateMode.Default, null);
	}

	public void Update(UpdateOptions options)
	{
		Update(options, UpdateMode.Default, null);
	}

	public void Update(UpdateOptions options, UpdateMode mode)
	{
		Update(options, mode, null);
	}

	public void Update(UpdateOptions options, UpdateMode mode, XmlaWarningCollection warnings)
	{
		Server.SendUpdate((IMajorObject)this, options, mode, warnings, null);
		OnAfterUpdate(options);
	}

	public void Update(UpdateOptions options, UpdateMode mode, XmlaWarningCollection warnings, ImpactDetailCollection impactResult)
	{
		Update(options, mode, warnings, impactResult, analyzeImpactOnly: false);
	}

	public void Update(UpdateOptions options, UpdateMode mode, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		if (impactResult == null)
		{
			throw new ArgumentNullException("impactResult");
		}
		Server.SendUpdate((IMajorObject)this, options, mode, warnings, impactResult);
		if (!analyzeImpactOnly)
		{
			Server.SendUpdate((IMajorObject)this, options, mode, warnings, null);
		}
		OnAfterUpdate(options);
	}

	internal virtual void OnAfterDrop()
	{
	}

	public void Drop()
	{
		DropPrivate(DropOptions.Default, null, null, analyzeImpactOnly: false);
	}

	public void Drop(DropOptions options)
	{
		DropPrivate(options, null, null, analyzeImpactOnly: false);
	}

	public void Drop(DropOptions options, XmlaWarningCollection warnings)
	{
		DropPrivate(options, warnings, null, analyzeImpactOnly: false);
	}

	public void Drop(DropOptions options, XmlaWarningCollection warnings, ImpactDetailCollection impactResult)
	{
		Drop(options, warnings, impactResult, analyzeImpactOnly: false);
	}

	public void Drop(DropOptions options, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		if (impactResult == null)
		{
			throw new ArgumentNullException("impactResult");
		}
		DropPrivate(options, warnings, impactResult, analyzeImpactOnly);
	}

	private void DropPrivate(DropOptions options, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		ModelComponentCollection modelComponentCollection = base.OwningCollection;
		Server parentServer = ((IMajorObject)this).ParentServer;
		if (parentServer == null || !parentServer.Connected)
		{
			throw new InvalidOperationException(SR.MajorObject_Delete_NoConnectedParentServer(GetType().Name, base.Name));
		}
		bool flag = (options & DropOptions.AlterOrDeleteDependents) != 0;
		bool ignoreFailures = (((options & DropOptions.IgnoreFailures) != DropOptions.Default) ? true : false);
		if (flag)
		{
			lock (parentServer.Connection)
			{
				Hashtable hashtable = new Hashtable();
				Hashtable hashtable2 = new Hashtable();
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				Hashtable hashtable3 = new Hashtable();
				Hashtable hashtable4 = new Hashtable();
				ImpactDetailCollection impactDetailCollection = new ImpactDetailCollection();
				bool captureXml = parentServer.CaptureXml;
				parentServer.CaptureXml = false;
				try
				{
					parentServer.Delete((IMajorObject)this, impactDetailCollection, ignoreFailures);
				}
				finally
				{
					parentServer.CaptureXml = captureXml;
				}
				GetDropDependents(hashtable, hashtable2);
				foreach (MajorObject invalidObject in impactDetailCollection.GetInvalidObjects())
				{
					if (hashtable2.Contains(invalidObject))
					{
						arrayList2.Add(((IMajorObject)invalidObject).ObjectReference);
					}
					else if (hashtable.Contains(invalidObject))
					{
						arrayList.Add(invalidObject);
					}
				}
				arrayList2.Add(((IMajorObject)this).ObjectReference);
				foreach (MajorObject key in hashtable.Keys)
				{
					hashtable3.Add(key, key.Clone(forceBodyLoading: true));
				}
				foreach (MajorObject key2 in hashtable2.Keys)
				{
					hashtable4.Add(key2, key2.OwningCollection);
				}
				modelComponentCollection.Remove(this);
				foreach (MajorObject key3 in hashtable2.Keys)
				{
					if (key3.OwningCollection != null)
					{
						key3.OwningCollection.Remove(key3);
					}
				}
				try
				{
					parentServer.SendBatch(arrayList2, arrayList);
				}
				catch
				{
					modelComponentCollection.Add(this);
					foreach (DictionaryEntry item in hashtable4)
					{
						((MajorObjectCollection)item.Value).Add((MajorObject)item.Key);
					}
					foreach (DictionaryEntry item2 in hashtable3)
					{
						((MajorObject)item2.Value).CopyTo((MajorObject)item2.Key, forceBodyLoading: true);
					}
					throw;
				}
			}
		}
		else if (impactResult == null)
		{
			parentServer.Delete((IMajorObject)this, null, ignoreFailures);
			modelComponentCollection.Remove(this);
		}
		else if (analyzeImpactOnly)
		{
			parentServer.Delete((IMajorObject)this, impactResult, ignoreFailures);
		}
		else
		{
			parentServer.Delete((IMajorObject)this, impactResult, ignoreFailures);
			parentServer.Delete((IMajorObject)this, null, ignoreFailures);
			modelComponentCollection.Remove(this);
		}
		OnAfterDrop();
	}

	internal bool CheckBody()
	{
		return null != Body;
	}

	protected internal abstract MajorObject Clone(bool forceBodyLoading);

	protected internal virtual void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (destination == null)
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		if (destination.OwningCollection == null)
		{
			destination.ID = base.ID;
		}
		destination.Name = base.Name;
		destination.CreatedTimestamp = CreatedTimestamp;
		destination.LastSchemaUpdate = LastSchemaUpdate;
		if (IsLoaded || forceBodyLoading)
		{
			if (!destination.IsLoaded)
			{
				((IMajorObject)destination).CreateBody();
			}
			destination.Description = Description;
			Annotations.CopyTo(destination.Annotations);
		}
	}

	public Hashtable GetUpdateOverwrites(bool fullExpansion)
	{
		Hashtable hashtable = new Hashtable();
		ImpactDetailCollection impactDetailCollection = new ImpactDetailCollection();
		Server parentServer = ((IMajorObject)this).ParentServer;
		Update(fullExpansion ? UpdateOptions.ExpandFull : UpdateOptions.Default, UpdateMode.Default, null, impactDetailCollection, analyzeImpactOnly: true);
		foreach (ImpactDetail item in (IEnumerable)impactDetailCollection)
		{
			if (item.Object is IMajorObject majorObject)
			{
				DateTime dateTime = parentServer.GetLastSchemaUpdate(majorObject);
				if (!((MajorObject)majorObject).LastSchemaUpdate.Equals(dateTime))
				{
					hashtable[majorObject] = dateTime;
				}
			}
		}
		if (!hashtable.Contains(this))
		{
			DateTime dateTime2 = parentServer.GetLastSchemaUpdate((IMajorObject)this);
			if (!LastSchemaUpdate.Equals(dateTime2))
			{
				hashtable.Add(this, dateTime2);
			}
		}
		if (hashtable.Count != 0)
		{
			return hashtable;
		}
		return null;
	}

	public virtual Hashtable GetDependents(Hashtable dependents)
	{
		return dependents;
	}

	public virtual Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		if (references == null)
		{
			references = new Hashtable();
		}
		if (base.Parent is MajorObject key)
		{
			references[key] = null;
		}
		return references;
	}

	internal object GetConfigurationValue(string settingName, string[] indexes, object defaultValue)
	{
		if (!(GetHostService(typeof(IHostConfigurationSettings)) is IHostConfigurationSettings hostConfigurationSettings))
		{
			return defaultValue;
		}
		object obj = hostConfigurationSettings.GetSetting(settingName, indexes);
		if (InternalState == MajorObjectState.Ready && obj == null && defaultValue != null)
		{
			hostConfigurationSettings.SetSetting(settingName, defaultValue, indexes);
			obj = defaultValue;
		}
		return obj;
	}

	internal bool SetConfigurationValue(string settingName, string[] indexes, object configValue)
	{
		if (!(GetHostService(typeof(IHostConfigurationSettings)) is IHostConfigurationSettings hostConfigurationSettings))
		{
			return false;
		}
		if (MajorObjectState.Loading == InternalState)
		{
			if (hostConfigurationSettings.GetSetting(settingName, indexes) == null)
			{
				hostConfigurationSettings.SetSetting(settingName, configValue, indexes);
			}
			return false;
		}
		hostConfigurationSettings.SetSetting(settingName, configValue, indexes);
		return true;
	}

	internal virtual object GetErrorConfigurationValue(ErrorConfiguration errorConfiguration, object defaultValue)
	{
		return defaultValue;
	}

	internal virtual void SetErrorConfigurationValue(ErrorConfiguration errorConfiguration, string value)
	{
	}

	protected internal virtual void GetCreateReferences(Hashtable createReferences, bool considerPermissions, bool considerPartitions)
	{
	}

	protected internal virtual void GetDropDependents(Hashtable dependentsToAlter, Hashtable dependentsToDrop)
	{
	}

	internal bool HasParentsIn(Hashtable hashtable)
	{
		if (hashtable == null)
		{
			return false;
		}
		IModelComponent parent = base.Parent;
		int num = 0;
		while (num < 10 && parent != null)
		{
			if (hashtable.Contains(parent))
			{
				return true;
			}
			num++;
			parent = parent.Parent;
		}
		return false;
	}

	internal bool IsBodyLoadable()
	{
		if (body == null)
		{
			return ((IMajorObject)this).ParentServer != null;
		}
		return true;
	}

	public bool Validate(ValidationResultCollection results)
	{
		return Validate(results, ValidationOptions.None);
	}

	public bool Validate(ValidationResultCollection results, ValidationOptions flags)
	{
		Server server = this as Server;
		IModelComponent parent = base.Parent;
		while (server == null && parent != null)
		{
			server = parent as Server;
			parent = parent.Parent;
		}
		if (server == null)
		{
			throw new AmoException(ValidationSR.ParentServerIsMissing);
		}
		return Validate(results, flags, server.Edition);
	}

	public bool Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition)
	{
		if (results == null)
		{
			throw new ArgumentNullException("results");
		}
		ValidationErrorCollection validationErrorCollection = new ValidationErrorCollection();
		bool result = Validate(validationErrorCollection, (flags & ValidationOptions.AddDetails) != 0, serverEdition);
		int i = 0;
		for (int count = validationErrorCollection.Count; i < count; i++)
		{
			ValidationError validationError = validationErrorCollection[i];
			if (validationError.Priority == ErrorPriority.High)
			{
				results.AddError((ModelComponent)validationError.Source, validationError.ErrorText);
			}
			else
			{
				results.AddErrorMedium((ModelComponent)validationError.Source, validationError.ErrorText);
			}
		}
		if ((flags & ValidationOptions.AddWarnings) != ValidationOptions.None || (flags & ValidationOptions.AddMessages) != ValidationOptions.None)
		{
			Database parentDatabase = ((IMajorObject)this).ParentDatabase;
			Validate(results, flags, serverEdition, parentDatabase?.DismissedValidationRules, parentDatabase?.DismissedValidationResults);
		}
		return result;
	}

	internal virtual void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
	}

	internal virtual Type GetBaseType()
	{
		throw new NotImplementedException();
	}

	internal virtual void CreateBodyInternal()
	{
		throw new NotImplementedException();
	}

	internal virtual Microsoft.AnalysisServices.Core.IObjectReference GetObjectReference()
	{
		throw new NotImplementedException();
	}
}
