using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Resources;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal sealed class DefaultDesignTimeResourceProviderFactory : DesignTimeResourceProviderFactory
{
	private sealed class DesignTimeAppResourceProvider : IResourceProvider
	{
		private IResourceProvider _appResourceProvider;

		IResourceReader IResourceProvider.ResourceReader
		{
			get
			{
				if (_appResourceProvider != null)
				{
					return _appResourceProvider.ResourceReader;
				}
				return null;
			}
		}

		public DesignTimeAppResourceProvider(DesignTimeResourceProviderFactoryService designTimeResourceService, string classKey, bool readOnlyResources)
		{
			if (!string.IsNullOrEmpty(classKey))
			{
				_appResourceProvider = new DesignTimePageResourceProvider(designTimeResourceService, classKey, readOnlyResources: true);
			}
		}

		object IResourceProvider.GetObject(string resourceKey, CultureInfo culture)
		{
			if (_appResourceProvider != null)
			{
				return _appResourceProvider.GetObject(resourceKey, culture);
			}
			return null;
		}
	}

	private sealed class DesignTimePageResourceProvider : IResourceProvider, IDesignTimeResourceWriter, IResourceWriter, IDisposable
	{
		private DesignTimeResourceProviderFactoryService _designTimeResourceService;

		private IResourceDictionary _pageResources;

		private IDictionary _reader;

		private bool _readOnlyResources;

		private string _classKey;

		private IResourceDictionary PageResources => _pageResources;

		IResourceReader IResourceProvider.ResourceReader
		{
			get
			{
				if (PageResources == null)
				{
					return null;
				}
				return new DictionaryResourceReader(PageResources);
			}
		}

		public DesignTimePageResourceProvider(DesignTimeResourceProviderFactoryService designTimeResourceService, string classKey, bool readOnlyResources)
		{
			_designTimeResourceService = designTimeResourceService;
			_readOnlyResources = readOnlyResources;
			_classKey = classKey;
			Load();
		}

		private void Load()
		{
			IDesignTimeResourceService designTimeResourceService = _designTimeResourceService.ServiceProvider.GetService(typeof(IDesignTimeResourceService)) as IDesignTimeResourceService;
			IResourceReader resourceReader = null;
			if (designTimeResourceService != null)
			{
				resourceReader = designTimeResourceService.GetResourceReader(_classKey, _designTimeResourceService.Culture);
			}
			if (_reader == null)
			{
				_reader = new HybridDictionary(caseInsensitive: true);
			}
			else
			{
				_reader.Clear();
			}
			if (resourceReader != null)
			{
				IDictionaryEnumerator enumerator = resourceReader.GetEnumerator();
				while (enumerator.MoveNext())
				{
					_reader.Add(enumerator.Key, enumerator.Value);
				}
			}
			if (_pageResources != null)
			{
				_pageResources.Clear();
				_pageResources = null;
			}
			_pageResources = new PageResourceDictionary(_reader, _readOnlyResources);
		}

		private void Flush()
		{
			IResourceWriter resourceWriter = null;
			try
			{
				if (PageResources == null || !PageResources.Persistable)
				{
					return;
				}
				IDesignTimeResourceService designTimeResourceService = (IDesignTimeResourceService)_designTimeResourceService.ServiceProvider.GetService(typeof(IDesignTimeResourceService));
				if (designTimeResourceService != null)
				{
					resourceWriter = designTimeResourceService.GetResourceWriter(_classKey, _designTimeResourceService.Culture);
				}
				if (resourceWriter == null)
				{
					return;
				}
				bool flag = false;
				IDictionaryEnumerator enumerator = PageResources.GetEnumerator();
				while (enumerator.MoveNext())
				{
					resourceWriter.AddResource((string)enumerator.Key, enumerator.Value);
					if (!_reader.Contains(enumerator.Key))
					{
						_reader.Add(enumerator.Key, enumerator.Value);
						flag = true;
					}
				}
				if (flag)
				{
					_pageResources.Clear();
					_pageResources = null;
					_pageResources = new PageResourceDictionary(_reader, _readOnlyResources);
				}
			}
			finally
			{
				if (resourceWriter != null)
				{
					resourceWriter.Close();
					resourceWriter = null;
				}
			}
		}

		private void AddResource(object key, object value)
		{
			if (PageResources != null)
			{
				PageResources[key] = value;
			}
		}

		private string CreateResourceKey(string resourceName, object obj)
		{
			IResourceDictionary resourceDictionary = null;
			if (string.IsNullOrEmpty(resourceName))
			{
				resourceDictionary = PageResources;
			}
			if (resourceDictionary == null)
			{
				return string.Empty;
			}
			return resourceDictionary.CreateResourceKey(obj);
		}

		object IResourceProvider.GetObject(string resourceKey, CultureInfo culture)
		{
			if (culture != CultureInfo.InvariantCulture)
			{
				throw new ArgumentException(SR.GetString(SR.Ids.OnlyInvariantCulture, CultureInfo.CurrentUICulture), "culture");
			}
			if (PageResources == null)
			{
				return null;
			}
			return PageResources[resourceKey];
		}

		string IDesignTimeResourceWriter.CreateResourceKey(string resourceName, object obj)
		{
			return CreateResourceKey(resourceName, obj);
		}

		void IResourceWriter.AddResource(string name, byte[] value)
		{
			AddResource(name, value);
		}

		void IResourceWriter.AddResource(string name, object value)
		{
			AddResource(name, value);
		}

		void IResourceWriter.AddResource(string name, string value)
		{
			PageResources[name] = value;
		}

		void IResourceWriter.Generate()
		{
			Flush();
		}

		void IResourceWriter.Close()
		{
		}

		void IDisposable.Dispose()
		{
			_designTimeResourceService = null;
			if (_pageResources != null)
			{
				_pageResources.Clear();
				_pageResources = null;
			}
			if (_reader != null)
			{
				_reader.Clear();
				_reader = null;
			}
		}
	}

	private sealed class DictionaryResourceReader : IResourceReader, IEnumerable, IDisposable
	{
		private IDictionary _resources;

		public DictionaryResourceReader(IDictionary resources)
		{
			_resources = resources;
		}

		IDictionaryEnumerator IResourceReader.GetEnumerator()
		{
			return _resources.GetEnumerator();
		}

		void IResourceReader.Close()
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _resources.GetEnumerator();
		}

		void IDisposable.Dispose()
		{
		}
	}

	internal interface IResourceDictionary : IDictionary, ICollection, IEnumerable
	{
		bool Persistable { get; }

		string CreateResourceKey(object obj);

		string CreateResourceKey(string key);
	}

	internal sealed class PageResourceDictionary : IResourceDictionary, IDictionary, ICollection, IEnumerable
	{
		private IDictionary _reader;

		private SortedList _writer;

		private IDictionary _resourceKeys;

		private bool _persistable;

		object IDictionary.this[object key]
		{
			get
			{
				object result = null;
				if (_reader != null && key != null)
				{
					result = _reader[key];
				}
				return result;
			}
			set
			{
				if (_writer != null && key != null)
				{
					_persistable = true;
					_writer[key] = value;
				}
			}
		}

		ICollection IDictionary.Keys
		{
			get
			{
				if (!ReadOnly)
				{
					return _writer.Keys;
				}
				return _reader.Keys;
			}
		}

		ICollection IDictionary.Values
		{
			get
			{
				if (!ReadOnly)
				{
					return _writer.Values;
				}
				return _reader.Values;
			}
		}

		private bool ReadOnly => _writer == null;

		bool IDictionary.IsReadOnly => ReadOnly;

		bool IDictionary.IsFixedSize => ReadOnly;

		bool IResourceDictionary.Persistable => _persistable;

		int ICollection.Count
		{
			get
			{
				if (!ReadOnly)
				{
					return _writer.Count;
				}
				return _reader.Count;
			}
		}

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public PageResourceDictionary(IDictionary reader, bool readOnlyResource)
		{
			_reader = new Hashtable(reader, StringComparer.InvariantCultureIgnoreCase);
			_persistable = false;
			if (!readOnlyResource)
			{
				_writer = new SortedList(reader);
				_resourceKeys = new HybridDictionary(caseInsensitive: true);
			}
		}

		void IDictionary.Clear()
		{
			if (_reader != null)
			{
				_reader.Clear();
				_reader = null;
			}
			if (_writer != null)
			{
				_writer.Clear();
				_writer = null;
			}
			if (_resourceKeys != null)
			{
				_resourceKeys.Clear();
				_resourceKeys = null;
			}
			_persistable = false;
		}

		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		bool IDictionary.Contains(object key)
		{
			throw new NotSupportedException();
		}

		string IResourceDictionary.CreateResourceKey(object obj)
		{
			string text = null;
			if (obj is Control control)
			{
				text = control.ID;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = obj.GetType().Name;
			}
			text += "Resource";
			return CreateKey(text);
		}

		string IResourceDictionary.CreateResourceKey(string key)
		{
			return CreateKey(key);
		}

		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException();
		}

		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			if (!ReadOnly)
			{
				return _writer.GetEnumerator();
			}
			return _reader.GetEnumerator();
		}

		void ICollection.CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotSupportedException();
		}

		private bool IsUsedKey(string key)
		{
			bool flag = false;
			if (!ReadOnly)
			{
				flag = _resourceKeys.Contains(key);
				if (!flag)
				{
					IEnumerator enumerator = _writer.Keys.GetEnumerator();
					while (enumerator.MoveNext())
					{
						string text = (string)enumerator.Current;
						if (text != null)
						{
							int num = text.IndexOf(key);
							if (num >= 0)
							{
								flag = true;
								break;
							}
						}
					}
				}
			}
			return flag;
		}

		private string CreateKey(string key)
		{
			string text = string.Empty;
			if (!ReadOnly)
			{
				int num = 1;
				text = key + num;
				while (IsUsedKey(text))
				{
					num++;
					text = key + num;
				}
				_resourceKeys[text] = string.Empty;
			}
			return text;
		}
	}

	private DesignTimeResourceProviderFactoryService _designTimeResourceService;

	private bool _readOnlyResources;

	private IResourceProvider _localResourceProvider;

	private Hashtable _globalResourceProviders = new Hashtable();

	internal DefaultDesignTimeResourceProviderFactory(DesignTimeResourceProviderFactoryService designTimeResourceService, bool readOnlyResources)
	{
		_designTimeResourceService = designTimeResourceService;
		_readOnlyResources = readOnlyResources;
	}

	public override IResourceProvider CreateDesignTimeGlobalResourceProvider(IServiceProvider serviceProvider, string classKey)
	{
		IResourceProvider resourceProvider = _globalResourceProviders[classKey] as IResourceProvider;
		if (resourceProvider == null)
		{
			resourceProvider = _designTimeResourceService.GetCachedGlobalResourceProvider(classKey);
			if (resourceProvider != null)
			{
				_globalResourceProviders[classKey] = resourceProvider;
			}
			else
			{
				resourceProvider = new DesignTimeAppResourceProvider(_designTimeResourceService, classKey, _readOnlyResources);
				_globalResourceProviders[classKey] = resourceProvider;
				_designTimeResourceService.SetCachedGlobalResourceProvider(classKey, resourceProvider);
			}
		}
		return resourceProvider;
	}

	public override IResourceProvider CreateDesignTimeLocalResourceProvider(IServiceProvider serviceProvider)
	{
		if (_localResourceProvider == null)
		{
			_localResourceProvider = new DesignTimePageResourceProvider(_designTimeResourceService, null, _readOnlyResources);
		}
		return _localResourceProvider;
	}

	public override IDesignTimeResourceWriter CreateDesignTimeLocalResourceWriter(IServiceProvider serviceProvider)
	{
		return new DesignTimePageResourceProvider(_designTimeResourceService, null, _readOnlyResources);
	}
}
