using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Streaming.Internal;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class TaskQueue
{
	private LinkedList<BaseTask> pendingValues;

	private Lock slock;

	public TaskQueue()
	{
		pendingValues = new LinkedList<BaseTask>();
		slock = Lock.CreateSpinLock();
	}

	public IEnumerable<BaseTask> DequeueThrough(DateTime finalDateTime, out DateTime? nextExecutionTime)
	{
		using (slock.Acquire())
		{
			Queue<BaseTask> queue = new Queue<BaseTask>();
			while (pendingValues.Count > 0)
			{
				BaseTask value = pendingValues.First.Value;
				if (value.ScheduledExecutionTime > finalDateTime)
				{
					break;
				}
				queue.Enqueue(value);
				pendingValues.RemoveFirst();
			}
			if (pendingValues.Count > 0)
			{
				nextExecutionTime = pendingValues.First.Value.ScheduledExecutionTime;
			}
			else
			{
				nextExecutionTime = null;
			}
			return queue;
		}
	}

	public void Enqueue(BaseTask task, out bool headModified)
	{
		using (slock.Acquire())
		{
			ScheduleInsertionScope scheduleInsertionScope = task.InsertionPolicy.CreateScope(task);
			BaseTask objA = ((pendingValues.First == null) ? null : pendingValues.First.Value);
			LinkedListNode<BaseTask> linkedListNode = pendingValues.First;
			SortedList<DateTime, LinkedListNode<BaseTask>> sortedList = new SortedList<DateTime, LinkedListNode<BaseTask>>();
			while (linkedListNode != null)
			{
				LinkedListNode<BaseTask> next = linkedListNode.Next;
				BaseTask baseTask = scheduleInsertionScope.Process(linkedListNode.Value);
				if (baseTask == null)
				{
					pendingValues.Remove(linkedListNode);
					linkedListNode.Value.Cancel();
				}
				else if (!object.Equals(baseTask, linkedListNode.Value))
				{
					pendingValues.Remove(linkedListNode);
					linkedListNode.Value = baseTask;
					sortedList.Add(baseTask.ScheduledExecutionTime, linkedListNode);
				}
				linkedListNode = next;
			}
			BaseTask taskToInsert = scheduleInsertionScope.TaskToInsert;
			if (taskToInsert != null)
			{
				LinkedListNode<BaseTask> value = new LinkedListNode<BaseTask>(taskToInsert);
				sortedList.Add(taskToInsert.ScheduledExecutionTime, value);
			}
			linkedListNode = pendingValues.First;
			foreach (LinkedListNode<BaseTask> value2 in sortedList.Values)
			{
				while (linkedListNode != null && linkedListNode.Value.ScheduledExecutionTime <= value2.Value.ScheduledExecutionTime)
				{
					linkedListNode = linkedListNode.Next;
				}
				if (linkedListNode != null)
				{
					pendingValues.AddAfter(linkedListNode, value2);
				}
				else
				{
					pendingValues.AddLast(value2);
				}
			}
			headModified = !object.ReferenceEquals(objA, pendingValues.First.Value);
		}
	}

	public void RemoveWhere(Predicate<BaseTask> predicate)
	{
		using (slock.Acquire())
		{
			LinkedListNode<BaseTask> linkedListNode = pendingValues.First;
			while (linkedListNode != null)
			{
				LinkedListNode<BaseTask> linkedListNode2 = linkedListNode;
				linkedListNode = linkedListNode.Next;
				if (predicate(linkedListNode2.Value))
				{
					pendingValues.Remove(linkedListNode2);
				}
			}
		}
	}
}
