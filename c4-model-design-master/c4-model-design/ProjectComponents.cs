using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ProjectComponents
    {
        private readonly C4 c4;

        // Components del Project Service
        public Component ProjectController { get; private set; }
        public Component EpicController { get; private set; }
        public Component UserStoryController { get; private set; }
        public Component TaskController { get; private set; }
        public Component ProjectManagementService { get; private set; }
        public Component ReportingService { get; private set; }
        public Component EstimationService { get; private set; }
        public Component ProjectRepository { get; private set; }
        public Component BacklogRepository { get; private set; }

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

            EpicController = projectService.AddComponent(
                "Epic Controller",
                "Gestión de épicas",
                "Spring Boot Controller"
            );

            UserStoryController = projectService.AddComponent(
                "User Story Controller",
                "Gestión de historias de usuario",
                "Spring Boot Controller"
            );

            TaskController = projectService.AddComponent(
                "Task Controller",
                "Gestión de tareas",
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

            EstimationService = projectService.AddComponent(
                "Estimation Service",
                "Gestión de story points y estimaciones",
                "Spring Service"
            );

            ProjectRepository = projectService.AddComponent(
                "Project Repository",
                "Acceso a datos de proyectos en BD centralizada",
                "Spring Data JPA"
            );

            BacklogRepository = projectService.AddComponent(
                "Backlog Repository",
                "Acceso a datos de backlog básico en BD centralizada",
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
            EpicController.Uses(ProjectManagementService, "Ejecuta lógica de negocio para épicas");
            UserStoryController.Uses(ProjectManagementService, "Ejecuta lógica de negocio para user stories");
            TaskController.Uses(ProjectManagementService, "Ejecuta lógica de negocio para tareas");

            // Controllers -> Repositories
            ProjectController.Uses(ProjectRepository, "CRUD de proyectos");
            EpicController.Uses(BacklogRepository, "Gestión de épicas");
            UserStoryController.Uses(BacklogRepository, "Gestión de historias de usuario");
            TaskController.Uses(BacklogRepository, "Gestión de tareas");

            // Services -> Repositories
            ProjectManagementService.Uses(ProjectRepository, "Acceso a datos de proyectos");
            ProjectManagementService.Uses(BacklogRepository, "Acceso a datos de backlog");
            ReportingService.Uses(ProjectRepository, "Genera reportes de proyectos");
            ReportingService.Uses(BacklogRepository, "Genera reportes de backlog");
            EstimationService.Uses(BacklogRepository, "Gestiona estimaciones");

            // Services internos
            ProjectManagementService.Uses(ReportingService, "Genera reportes automáticos");
            ProjectManagementService.Uses(EstimationService, "Calcula estimaciones");
            EstimationService.Uses(ProjectManagementService, "Actualiza métricas de proyecto");

            // Relación con la base de datos
            ProjectRepository.Uses(centralDatabase, "Lee y escribe datos de proyectos", "JDBC");
            BacklogRepository.Uses(centralDatabase, "Lee y escribe datos de backlog", "JDBC");

            // Relación con el API Gateway
            apiGateway.Uses(ProjectController, "Envía solicitudes de gestión de proyectos", "HTTP/REST");
            apiGateway.Uses(EpicController, "Envía solicitudes de gestión de épicas", "HTTP/REST");
            apiGateway.Uses(UserStoryController, "Envía solicitudes de gestión de user stories", "HTTP/REST");
            apiGateway.Uses(TaskController, "Envía solicitudes de gestión de tareas", "HTTP/REST");

            // Relación con Message Queue
            ProjectController.Uses(messageQueue, "Publica eventos de proyecto", "JMS");
            ProjectManagementService.Uses(messageQueue, "Publica eventos de cambios importantes", "JMS");

            // Relaciones con otros servicios
            ProjectController.Uses(aiService, "Solicita generación de contenido automático", "HTTP/REST");
            ProjectManagementService.Uses(aiService, "Solicita priorización automática", "HTTP/REST");
            ProjectController.Uses(subscriptionService, "Valida límites de plan", "HTTP/REST");
            ProjectController.Uses(scrumArtifactsService, "Consulta artefactos Scrum relacionados", "HTTP/REST");

            // Relación con sistema externo
            ProjectController.Uses(googleMeet, "Crea reuniones para ceremonias", "Google Meet API");

            // Relaciones adicionales para flujos completos
            EstimationService.Uses(ProjectController, "Notifica cambios en estimaciones");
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
            
            styles.Add(new ElementStyle("Estimation") { 
                Background = "#8e24aa", 
                Color = "#ffffff",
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

            // Agregar todos los componentes del Project Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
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


        }
    }
}
