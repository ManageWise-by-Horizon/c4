using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ProjectComponents
    {
        private readonly C4 c4;

        // Project Management Layers
        public Component ProjectManagementInterfaceLayer { get; private set; }
        public Component ProjectManagementApplicationLayer { get; private set; }
        public Component ProjectManagementDomainLayer { get; private set; }
        public Component ProjectManagementInfrastructureLayer { get; private set; }

        public ProjectComponents(C4 c4)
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
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var projectService = scrumPlatform.Containers.First(c => c.Name == "Project Management Service");

            // Interface Layer
            ProjectManagementInterfaceLayer = projectService.AddComponent(
                "Project Management Interface Layer",
                "Controladores REST que exponen endpoints para la gestión de proyectos, equipos y OKRs.",
                "Spring Boot Controllers"
            );

            // Application Layer
            ProjectManagementApplicationLayer = projectService.AddComponent(
                "Project Management Application Layer",
                "Servicios de aplicación que orquestan los casos de uso de negocio.",
                "Spring Services"
            );

            // Domain Layer
            ProjectManagementDomainLayer = projectService.AddComponent(
                "Project Management Domain Layer",
                "Modelo de dominio con entidades, agregados y lógica de negocio pura.",
                "Domain Model"
            );

            // Infrastructure Layer
            ProjectManagementInfrastructureLayer = projectService.AddComponent(
                "Project Management Infrastructure Layer",
                "Repositorios y adaptadores para persistencia y comunicación externa.",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            // Obtener contenedores relacionados
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            var aiService = scrumPlatform.Containers.First(c => c.Name == "AI Integration Service");
            var scrumArtifactsService = scrumPlatform.Containers.First(c => c.Name == "Scrum Artifacts Service");
            var subscriptionService = scrumPlatform.Containers.First(c => c.Name == "Subscription Service");

            // Relaciones entre capas arquitectónicas
            apiGateway.Uses(ProjectManagementInterfaceLayer, "Envía solicitudes HTTP", "HTTP/REST");
            ProjectManagementInterfaceLayer.Uses(ProjectManagementApplicationLayer, "Delega casos de uso");
            ProjectManagementApplicationLayer.Uses(ProjectManagementDomainLayer, "Utiliza lógica de negocio");
            ProjectManagementApplicationLayer.Uses(ProjectManagementInfrastructureLayer, "Solicita persistencia");
            ProjectManagementInfrastructureLayer.Uses(ProjectManagementDomainLayer, "Reconstruye agregados");
            ProjectManagementInfrastructureLayer.Uses(centralDatabase, "Persiste datos", "JDBC");

            // Relaciones con otros bounded contexts
            ProjectManagementApplicationLayer.Uses(aiService, "Solicita servicios de IA", "HTTP/REST");
            ProjectManagementApplicationLayer.Uses(subscriptionService, "Valida límites de plan", "HTTP/REST");
            ProjectManagementApplicationLayer.Uses(scrumArtifactsService, "Consulta artefactos Scrum", "HTTP/REST");
            ProjectManagementApplicationLayer.Uses(messageQueue, "Publica eventos de dominio", "JMS");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Solo estilos específicos únicos para el Project Management Service
            // Los estilos básicos (Component, Spring Boot Controller, Spring Service, Spring Data JPA)
            // ya están definidos en otros diagramas de componentes

            // Estilos para las capas arquitectónicas
            styles.Add(new ElementStyle("Interface Layer") { 
                Background = "#1976D2", 
                Color = "#000000",
                Shape = Shape.Component 
            });

            styles.Add(new ElementStyle("Application Layer") {
                Background = "#1976D2",
                Color = "#000000",
                Shape = Shape.Component
            });
            
            styles.Add(new ElementStyle("Domain Layer") { 
                Background = "#1976D2", 
                Color = "#000000",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Infrastructure Layer") {
                Background = "#1976D2",
                Color = "#000000",
                Shape = Shape.Component
            });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var projectService = scrumPlatform.Containers.First(c => c.Name == "Project Management Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                projectService,
                "ProjectComponents",
                "Componentes del servicio de Project Management (Enfoque DDD)"
            );
            
            componentView.AddAllComponents();

            // Obtener contenedores y sistemas externos para la vista
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            var aiService = scrumPlatform.Containers.First(c => c.Name == "AI Integration Service");
            var scrumArtifactsService = scrumPlatform.Containers.First(c => c.Name == "Scrum Artifacts Service");
            var subscriptionService = scrumPlatform.Containers.First(c => c.Name == "Subscription Service");

            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(messageQueue);
            componentView.Add(aiService);
            componentView.Add(scrumArtifactsService);
            componentView.Add(subscriptionService);

            // Aplicar tags para estilos de capas
            ProjectManagementInterfaceLayer.AddTags("Interface Layer");
            ProjectManagementApplicationLayer.AddTags("Application Layer");
            ProjectManagementDomainLayer.AddTags("Domain Layer");
            ProjectManagementInfrastructureLayer.AddTags("Infrastructure Layer");
        }
    }
}
