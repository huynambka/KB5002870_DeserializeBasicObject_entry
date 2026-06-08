using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Web.Common;

public class FileCollectionStatesManager
{
	private readonly Dictionary<string, FileCollectionErrorState> m_fileCollectionStates;

	private IExclusiveLockProvider m_lockProvider;

	public FileCollectionStatesManager(IExclusiveLockProvider lockProvider)
	{
		m_fileCollectionStates = new Dictionary<string, FileCollectionErrorState>();
		m_lockProvider = lockProvider;
	}

	public void AddState(FileCollectionErrorState state, out string stateKey)
	{
		stateKey = null;
		using (m_lockProvider.GetLock())
		{
			if (state != null)
			{
				stateKey = Guid.NewGuid().ToString();
				m_fileCollectionStates.Add(stateKey, state);
			}
		}
	}

	public void RemoveState(string stateKey)
	{
		using (m_lockProvider.GetLock())
		{
			UnsafeRemoveState(stateKey);
		}
	}

	public FileCollectionErrorState GetState(string stateKey)
	{
		using (m_lockProvider.GetLock())
		{
			UnsafeValidateMappings();
			return UnsafeFetchAndRemoveState(stateKey);
		}
	}

	public void Clear()
	{
		using (m_lockProvider.GetLock())
		{
			m_fileCollectionStates.Clear();
		}
	}

	private void UnsafeValidateMappings()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, FileCollectionErrorState> fileCollectionState in m_fileCollectionStates)
		{
			FileCollectionErrorState value = fileCollectionState.Value;
			if (DateTime.Now.Subtract(value.CreatedTime).Days >= 1 || !File.Exists(value.FileName))
			{
				list.Add(fileCollectionState.Key);
			}
		}
		foreach (string item in list)
		{
			UnsafeRemoveState(item);
		}
	}

	private FileCollectionErrorState UnsafeFetchAndRemoveState(string stateKey)
	{
		if (m_fileCollectionStates.TryGetValue(stateKey, out var value))
		{
			UnsafeRemoveState(stateKey);
		}
		return value;
	}

	private void UnsafeRemoveState(string stateKey)
	{
		m_fileCollectionStates.Remove(stateKey);
	}
}
