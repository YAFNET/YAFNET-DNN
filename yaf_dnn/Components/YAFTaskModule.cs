/* Yet Another Forum.NET
 * Copyright (C) 2003-2005 Bjørnar Henden
 * Copyright (C) 2006-2013 Jaben Cargman
 * Copyright (C) 2014-2026 Ingo Herbote
 * https://www.yetanotherforum.net/
 * 
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * See the NOTICE file distributed with this work for additional
 * information regarding copyright ownership.
 * You may obtain a copy of the License at
 *
 *     https://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

namespace YAF.DotNetNuke.Components;

using System.Web;

using Autofac;

using YAF.Core;
using YAF.Types.Attributes;
using YAF.Types.EventProxies;
using YAF.Types.Interfaces;
using YAF.Types.Interfaces.Events;

/// <summary>
/// Lifecycle module used to throw events around...
/// </summary>
public class YafTaskModule : IHttpModule, IHaveServiceLocator
{
    /// <summary>
    ///   The _app instance.
    /// </summary>
    protected HttpApplication AppInstance;

    /// <summary>
    ///   The _module initialized.
    /// </summary>
    protected bool ModuleInitialized;


    /// <summary>
    /// The lock object.
    /// </summary>
    protected readonly object lockObject = new();

    /// <summary>
    ///   Gets or sets the logger associated with the object.
    /// </summary>
    [Inject]
    public ILoggerService Logger { get; set; }

    [Inject]
    public IServiceLocator ServiceLocator { get; set; }

    /// <summary>
    /// Bootstrapping fun
    /// </summary>
    /// <param name="context">
    /// The http application.
    /// </param>
    public void Init(HttpApplication context)
    {
        if (this.ModuleInitialized)
        {
            return;
        }

        // create a lock so no other instance can affect the static variable
        lock (this.lockObject)
        {
            if (!this.ModuleInitialized)
            {
                this.AppInstance = context;

                // set the httpApplication as early as possible...
                GlobalContainer.Container.Resolve<CurrentHttpApplicationStateBaseProvider>().Instance =
                    new HttpApplicationStateWrapper(context.Application);

                GlobalContainer.Container.Resolve<IInjectServices>().Inject(this);

                this.ModuleInitialized = true;
            }
        }

        // app init notification...
        this.Get<IRaiseEvent>().RaiseIssolated(new HttpApplicationInitEvent(this.AppInstance), null);
    }

    /// <summary>
    /// Disposes of the resources (other than memory) used by the module that implements <see cref="T:System.Web.IHttpModule"/>.
    /// </summary>
    void IHttpModule.Dispose()
    {
    }
}