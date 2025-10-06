using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ProjectComponents
    {
        private readonly C4 c4;

        // Components del Project Service
        public Component ProjectController { get; private set; }
        public Component OKRController { get; private set; }
        public Component ProjectManagementService { get; private set; }
        public Component ReportingService { get; private set; }
        public Component OKRService { get; private set; }
        public Component ProjectRepository { get; private set; }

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
            // Buscar el contenedor Project Service
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var projectService = scrumPlatform.Containers.First(c => c.Name == "Project Management Service");

            // Crear componentes del Project Service
            ProjectController = projectService.AddComponent(
                "Project Controller",
                "CRUD de proyectos y equipos",
                "Spring Boot Controller"
            );

            OKRController = projectService.AddComponent(
                "OKR Controller",
                "Gestión de OKRs (Objectives and Key Results)",
                "Spring Boot Controller"
            );

            ProjectManagementService = projectService.AddComponent(
                "Project Management Service",
                "Lógica de negocio para gestión de proyectos",
                "Spring Service"
            );

            ReportingService = projectService.AddComponent(
                "Reporting Service",
                "Generación de reportes básicos de proyecto",
                "Spring Service"
            );

            OKRService = projectService.AddComponent(
                "OKR Service",
                "Lógica de negocio para la gestión de OKRs",
                "Spring Service"
            );

            ProjectRepository = projectService.AddComponent(
                "Project Repository",
                "Acceso a datos de proyectos en BD centralizada",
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
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            // Relaciones entre componentes del Project Service
            // Controllers -> Services
            ProjectController.Uses(ProjectManagementService, "Ejecuta lógica de negocio para proyectos");
            OKRController.Uses(OKRService, "Ejecuta lógica de negocio para OKRs");

            // Services -> Repositories
            ProjectManagementService.Uses(ProjectRepository, "Acceso a datos de proyectos");
            ReportingService.Uses(ProjectRepository, "Genera reportes de proyectos");
            OKRService.Uses(ProjectRepository, "Acceso a datos de OKRs");

            // Services internos
            ProjectManagementService.Uses(ReportingService, "Genera reportes automáticos");
            ProjectManagementService.Uses(OKRService, "Gestiona OKRs del proyecto");

            // Relación con la base de datos
            ProjectRepository.Uses(centralDatabase, "Lee y escribe datos de proyectos y OKRs", "JDBC");

            // Relación con el API Gateway
            apiGateway.Uses(ProjectController, "Envía solicitudes de gestión de proyectos", "HTTP/REST");
            apiGateway.Uses(OKRController, "Envía solicitudes de gestión de OKRs", "HTTP/REST");

            // Relación con Message Queue
            ProjectController.Uses(messageQueue, "Publica eventos de proyecto", "JMS");
            ProjectManagementService.Uses(messageQueue, "Publica eventos de cambios importantes", "JMS");
            OKRService.Uses(messageQueue, "Publica eventos de actualización de OKRs", "JMS");

            // Relaciones con otros servicios
            ProjectManagementService.Uses(aiService, "Solicita priorización automática de proyectos", "HTTP/REST");
            ProjectController.Uses(subscriptionService, "Valida límites de plan para creación de proyectos", "HTTP/REST");
            ProjectController.Uses(scrumArtifactsService, "Consulta artefactos Scrum relacionados", "HTTP/REST");

            // Relación con sistema externo
            ProjectController.Uses(googleMeet, "Crea reuniones para ceremonias", "Google Meet API");

            // Relaciones adicionales para flujos completos
            ReportingService.Uses(ProjectController, "Entrega reportes generados");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Solo estilos específicos únicos para el Project Management Service
            // Los estilos básicos (Component, Spring Boot Controller, Spring Service, Spring Data JPA)
            // ya están definidos en otros diagramas de componentes

            // Estilos específicos para funcionalidades de proyecto (únicos de este servicio)
            styles.Add(new ElementStyle("Project Management") { 
                Background = "#3949ab", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Reporting") { 
                Background = "#43a047", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("OKR Management") {
                Background = "#fbc02d",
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
                "Componentes del servicio de Project Management"
            );
            
            componentView.AddAllComponents();

            // Obtener contenedores y sistemas externos para la vista
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            var aiService = scrumPlatform.Containers.First(c => c.Name == "AI Integration Service");
            var scrumArtifactsService = scrumPlatform.Containers.First(c => c.Name == "Scrum Artifacts Service");
            var subscriptionService = scrumPlatform.Containers.First(c => c.Name == "Subscription Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(messageQueue);
            componentView.Add(aiService);
            componentView.Add(scrumArtifactsService);
            componentView.Add(subscriptionService);
            componentView.Add(googleMeet);

            // Aplicar tags para estilos
            ProjectManagementService.AddTags("Project Management");
            ReportingService.AddTags("Reporting");
            OKRService.AddTags("OKR Management");
            OKRController.AddTags("OKR Management");
        }
    }
}
