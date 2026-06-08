using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal static class ApplicationFactory
{
	private class DesignTimeApplication : IDesignTimeApplication, IReadonlyDesignTimeApplication, IDisposable
	{
		private readonly UserObjectDesignLock designLock;

		private readonly IObjectStore accessStore;

		private readonly IApplicationContext context;

		private bool isDisposed;

		public DesignTimeApplication(IApplicationContext context, IDatabaseConfiguration databaseConfiguration)
		{
			designLock = new UserObjectDesignLock(databaseConfiguration);
			accessStore = new ObjectStore();
			this.context = context;
		}

		public T GetObject<T>(int id) where T : AccessObject
		{
			return accessStore.GetObject<T>(id);
		}

		public T GetObject<T>(string name, AccessObjectType type) where T : AccessObject
		{
			return accessStore.GetObject<T>(name, type);
		}

		public IEnumerable<AccessObject> GetObjects()
		{
			return accessStore.GetObjects();
		}

		public IEnumerable<AccessObject> GetObjectTree(int id)
		{
			return accessStore.GetObjectTree(id);
		}

		public void Create(AccessObject obj)
		{
			accessStore.Create(obj);
		}

		public ObjectUpdateResult Update(AccessObject obj)
		{
			AccessObject accessObject = new AccessObject();
			accessObject.ID = obj.ID;
			accessObject.Version = obj.Version;
			accessObject.Description = obj.Description;
			accessObject.DefinitionNode = obj.DefinitionNode;
			AccessObject item = accessObject;
			List<ObjectUpdateResult> list = Update(new List<AccessObject> { item });
			return list[0];
		}

		public List<ObjectUpdateResult> Update(List<AccessObject> objectsToUpdate)
		{
			ObjectUpdater objectUpdater = new ObjectUpdater(accessStore, objectsToUpdate);
			return objectUpdater.UpdateObjects(context);
		}

		public void Dispose()
		{
			Close();
			isDisposed = true;
			GC.SuppressFinalize(this);
		}

		~DesignTimeApplication()
		{
			Close();
		}

		private void Close()
		{
			if (!isDisposed && designLock != null)
			{
				designLock.Dispose();
			}
		}
	}

	public static IDesignTimeApplication OpenForDesigning(IApplicationContext context)
	{
		context.ValidatePrivileges(UserPrivileges.Author);
		return new DesignTimeApplication(context, ContextScope.Current.Application.DatabaseConfiguration);
	}
}
