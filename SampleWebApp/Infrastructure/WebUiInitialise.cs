#region licence
// The MIT License (MIT)
// 
// Filename: WebUiInitialise.cs
// Date Created: 2014/05/20
// 
// Copyright (c) 2014 Jon Smith (www.selectiveanalytics.com & www.thereformedprogrammer.net)
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
#endregion
using System;
using Autofac;
using GenericLibsBase;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SampleWebApp.Properties;
using ServiceLayer.Startup;

namespace SampleWebApp.Infrastructure
{
    public enum HostTypes { NotSet, LocalHost, WebWiz, Azure };

    public static class WebUiInitialise
    {
        private const bool ResetIndentityDatabase = false;

        private const string WebWizLog4NetRelPath = "Log4Net.xml";

        public const string DatabaseConnectionStringName = "SampleWebAppDb";

        public static HostTypes HostType { get; private set; }

        public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            Settings.Initialize(configuration);
            HostType = DecodeHostType(Settings.Default.HostTypeString);
            var canDropCreateDatabase = HostType != HostTypes.WebWiz;

            SetupLogging(HostType);

            ServiceLayerInitialise.InitialiseThis(HostType == HostTypes.Azure, canDropCreateDatabase);
        }

        public static void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new ServiceLayerModule());
        }

        public static void Configure(IApplicationBuilder app)
        {
        }

        private static HostTypes DecodeHostType(string hostTypeString)
        {
            HostTypes hostType;
            Enum.TryParse(hostTypeString, true, out hostType);
            return hostType;
        }

        private static void SetupLogging(HostTypes hostType)
        {
            switch (hostType)
            {
                case HostTypes.NotSet:
                    break;
                case HostTypes.LocalHost:
                case HostTypes.WebWiz:
                    var log4NetPath = System.IO.Path.Combine(AppContext.BaseDirectory, WebWizLog4NetRelPath);
                    log4net.Config.XmlConfigurator.ConfigureAndWatch(new System.IO.FileInfo(log4NetPath));
                    GenericLibsBaseConfig.SetLoggerMethod = name => new Log4NetGenericLogger(name);
                    break;
                case HostTypes.Azure:
                    GenericLibsBaseConfig.SetLoggerMethod = name => new TraceGenericLogger(name);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("hostType");
            }

            GenericLibsBaseConfig.GetLogger("LoggerSetup").Info("We have just assegned a logger.");
        }
    }
}