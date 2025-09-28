using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class DeploymentDiagram
    {
        private readonly C4 c4;

        // Deployment Nodes
        public DeploymentNode VercelNode { get; private set; }
        public DeploymentNode AzureCloudNode { get; private set; }
        public DeploymentNode MobileDevicesNode { get; private set; }

        public DeploymentDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            // Crear el entorno de producción
            var productionEnvironment = c4.Model.AddDeploymentNode("Production", "Production Environment", "Live");

            // Vercel - Hosting frontend
            VercelNode = productionEnvironment.AddDeploymentNode(
                "Vercel", 
                "Hosting static sites and web apps", 
                "Vercel"
            );

            // Landing Page en Vercel
            var landingPageNode = VercelNode.AddDeploymentNode(
                "Landing Page Hosting",
                "Static site hosting for landing page",
                "Vercel"
            );

            // Web Application en Vercel
            var webAppNode = VercelNode.AddDeploymentNode(
                "Web Application Hosting",
                "Server-side rendering and static hosting",
                "Vercel"
            );

            // Azure Cloud - Backend y bases de datos
            AzureCloudNode = productionEnvironment.AddDeploymentNode(
                "Azure Cloud",
                "Microsoft Azure Platform",
                "Azure"
            );

            // App Service para microservicios
            var appServiceNode = AzureCloudNode.AddDeploymentNode(
                "App Service Plan",
                "Hosting microservices - P2V2 tier",
                "Azure App Service"
            );

            // Bases de datos en Azure
            var mainDatabaseNode = AzureCloudNode.AddDeploymentNode(
                "Azure Database for PostgreSQL - Main",
                "Centralized Managed PostgreSQL Database - GP_Standard_D4s_v3",
                "Azure Database"
            );

            var aiDatabaseNode = AzureCloudNode.AddDeploymentNode(
                "Azure Database for PostgreSQL - AI",
                "AI Specialized Managed PostgreSQL Database - GP_Standard_D4s_v3",
                "Azure Database"
            );

            // Message Queue en Azure
            var messageQueueNode = AzureCloudNode.AddDeploymentNode(
                "ActiveMQ Broker",
                "Message Queue Service on Azure VM",
                "ActiveMQ on Azure VM"
            );

            // Mobile Devices
            MobileDevicesNode = productionEnvironment.AddDeploymentNode(
                "Mobile Devices",
                "End-user smartphones and tablets",
                "Mobile Runtime"
            );

            // Obtener los contenedores del modelo
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var landingPage = scrumPlatform.Containers.First(c => c.Name == "Landing Page");
            var webApp = scrumPlatform.Containers.First(c => c.Name == "Web Application");
            var mobileApp = scrumPlatform.Containers.First(c => c.Name == "Mobile Application");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var iamService = scrumPlatform.Containers.First(c => c.Name == "IAM Service");
            var profileService = scrumPlatform.Containers.First(c => c.Name == "Profile Service");
            var subscriptionService = scrumPlatform.Containers.First(c => c.Name == "Subscription Service");
            var projectService = scrumPlatform.Containers.First(c => c.Name == "Project Management Service");
            var scrumArtifactsService = scrumPlatform.Containers.First(c => c.Name == "Scrum Artifacts Service");
            var aiService = scrumPlatform.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = scrumPlatform.Containers.First(c => c.Name == "Notification Service");
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var aiDatabase = scrumPlatform.Containers.First(c => c.Name == "AI Database");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");

            // Desplegar contenedores en los nodos correspondientes
            landingPageNode.Add(landingPage);
            webAppNode.Add(webApp);
            MobileDevicesNode.Add(mobileApp);

            // Desplegar microservicios en App Service
            appServiceNode.Add(apiGateway);
            appServiceNode.Add(iamService);
            appServiceNode.Add(profileService);
            appServiceNode.Add(subscriptionService);
            appServiceNode.Add(projectService);
            appServiceNode.Add(scrumArtifactsService);
            appServiceNode.Add(aiService);
            appServiceNode.Add(notificationService);

            // Desplegar bases de datos
            mainDatabaseNode.Add(centralDatabase);
            aiDatabaseNode.Add(aiDatabase);

            // Desplegar message queue
            messageQueueNode.Add(messageQueue);
        }

        private void AddRelationships()
        {
            // En un deployment diagram, las relaciones entre contenedores ya están definidas
            // en el container diagram y se heredan automáticamente cuando los contenedores
            // están desplegados en los deployment nodes.
            
            // Aquí podemos agregar relaciones específicas de infraestructura si es necesario:
            
            // Ejemplo de relaciones de red entre deployment nodes
            // VercelNode -> AzureCloudNode (las apps de Vercel se comunican con los servicios en Azure)
            // MobileDevicesNode -> VercelNode (dispositivos móviles acceden a través de Vercel)
            // MobileDevicesNode -> AzureCloudNode (dispositivos móviles pueden acceder directamente a la API)
            
            // Las relaciones entre los contenedores desplegados se muestran automáticamente
            // basadas en las relaciones definidas en el Container Diagram
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Estilos para deployment nodes
            styles.Add(new ElementStyle(Tags.DeploymentNode) { 
                Background = "#6d4c41", 
                Color = "#ffffff",
                Shape = Shape.Box 
            });

            // Estilos específicos para diferentes tipos de deployment nodes
            styles.Add(new ElementStyle("Vercel") { 
                Background = "#000000", 
                Color = "#ffffff",
                Shape = Shape.Box 
            });

            styles.Add(new ElementStyle("Azure") { 
                Background = "#0078d4", 
                Color = "#ffffff",
                Shape = Shape.Box 
            });

            styles.Add(new ElementStyle("Azure App Service") { 
                Background = "#0078d4", 
                Color = "#ffffff",
                Shape = Shape.Box 
            });

            styles.Add(new ElementStyle("Azure Database") { 
                Background = "#004578", 
                Color = "#ffffff",
                Shape = Shape.Cylinder 
            });

            styles.Add(new ElementStyle("Mobile Runtime") { 
                Background = "#4caf50", 
                Color = "#ffffff",
                Shape = Shape.MobileDevicePortrait 
            });

            styles.Add(new ElementStyle("ActiveMQ on Azure VM") { 
                Background = "#ff6d00", 
                Color = "#000000",
                Shape = Shape.Pipe 
            });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            
            var deploymentView = c4.ViewSet.CreateDeploymentView(
                scrumPlatform,
                "ProductionDeployment",
                "Diagrama de deployment con frontend en Vercel, backend en Azure y base de datos centralizada + AI especializada"
            );

            // Agregar todos los deployment nodes del entorno de producción
            deploymentView.AddAllDeploymentNodes();

            // Para deployment views, solo se pueden agregar deployment nodes
            // Los sistemas externos y personas ya están relacionados a través de los containers
            // que están desplegados en los deployment nodes
        }
    }
}
