using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventCenter : Singleton<EventCenter>
{
    private Dictionary<Type, IEventContainer> eventDic=new();

    /// <summary>
    /// 添加监听
    /// </summary>
    /// <param name="eventName">监听事件名</param>
    /// <param name="action">回调函数</param>
    public void AddListener<T>(UnityAction<T> action)
    {
        Type key=typeof(T);
        if (!eventDic.ContainsKey(key))
        {
            EventContainer<T> container=new EventContainer<T>();
            container.action = action;

            eventDic.Add(key, container);
            return;
        }

        (eventDic[key] as EventContainer<T>).action += action;
    }

    /// <summary>
    /// 移除监听
    /// </summary>
    /// <param name="eventName">监听事件名</param>
    /// <param name="action">回调函数</param>
    public void RemoveListener<T>( UnityAction<T> action)
    {
        Type key=typeof(T);

        if(!eventDic.ContainsKey(key))
        {
            return;
        }

        (eventDic[key] as EventContainer<T>).action -= action;

        if ((eventDic[key] as EventContainer<T>).action == null)
        {
            eventDic.Remove(key);
        }
    }

    /// <summary>
    /// 触发事件
    /// </summary>
    /// <param name="eventName">事件名</param>
    public void EventTrigger<T>(T args)
    {
        Type key = typeof(T);

        if (!eventDic.ContainsKey(key))
        {
            return;
        }

         (eventDic[key] as EventContainer<T>).action?.Invoke(args);
    }

    //事件容器基类
    private interface IEventContainer { }

    //事件容器类
    private class EventContainer<T> : IEventContainer
    {
        public UnityAction<T> action;
    }
}
