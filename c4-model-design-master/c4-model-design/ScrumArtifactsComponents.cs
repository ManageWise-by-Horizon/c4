using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ScrumArtifactsComponentsDiagram
    {
        private readonly C4 c4;

        // Controllers para artefactos principales
        public Component ProductBacklogController { get; private set; }
        public Component SprintBacklogController { get; private set; }
        public Component IncrementController { get; private set; }
        public Component DefinitionOfDoneController { get; private set; }
        public Component EpicController { get; private set; }
        public Component UserStoryController { get; private set; }
        public Component TaskController { get; private set; }

        // Controllers para ceremonias Scrum
        public Component SprintController { get; private set; }
        public Component SprintPlanningController { get; private set; }

        // Services especializados en Scrum
        public Component ProductBacklogService { get; private set; }
        public Component SprintBacklogService { get; private set; }
        public Component IncrementService { get; private set; }
        public Component DefinitionOfDoneService { get; private set; }
        public Component EstimationService { get; private set; }

        // Services para ceremonias
        public Component SprintPlanningService { get; private set; }

        // Repositories especializados
        public Component ProductBacklogRepository { get; private set; }
        public Component SprintBacklogRepository { get; private set; }
        public Component SprintRepository { get; private set; }
        public Component IncrementRepository { get; private set; }
        public Component BacklogRepository { get; private set; }

        public ScrumArtifactsComponentsDiagram(C4 c4)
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
            // FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var scrumArtifactsService = managewise.Containers.First(c => c.Name == "Scrum Artifacts Service");

            // Controllers para artefactos principales
            ProductBacklogController = scrumArtifactsService.AddComponent(
                "Product Backlog Controller",
                "Gestión del Product Backlog y priorización",
                "Spring Boot Controller"
            );

            SprintBacklogController = scrumArtifactsService.AddComponent(
                "Sprint Backlog Controller",
                "Gestión del Sprint Backlog y compromisos",
                "Spring Boot Controller"
            );

            IncrementController = scrumArtifactsService.AddComponent(
                "Increment Controller",
                "Gestión de incrementos de producto",
                "Spring Boot Controller"
            );

            DefinitionOfDoneController = scrumArtifactsService.AddComponent(
                "Definition of Done Controller",
                "Gestión de criterios de aceptación y DoD",
                "Spring Boot Controller"
            );

            EpicController = scrumArtifactsService.AddComponent(
                "Epic Controller",
                "Gestión de épicas",
                "Spring Boot Controller"
            );

            UserStoryController = scrumArtifactsService.AddComponent(
                "User Story Controller",
                "Gestión de historias de usuario",
                "Spring Boot Controller"
            );

            TaskController = scrumArtifactsService.AddComponent(
                "Task Controller",
                "Gestión de tareas",
                "Spring Boot Controller"
            );

            // Controllers para ceremonias Scrum
            SprintController = scrumArtifactsService.AddComponent(
                "Sprint Controller",
                "Gestión completa del ciclo de vida de sprints",
                "Spring Boot Controller"
            );

            SprintPlanningController = scrumArtifactsService.AddComponent(
                "Sprint Planning Controller",
                "Gestión de ceremonias de planning",
                "Spring Boot Controller"
            );

            // Services especializados en Scrum
            ProductBacklogService = scrumArtifactsService.AddComponent(
                "Product Backlog Service",
                "Lógica de negocio para Product Backlog",
                "Spring Service"
            );

            SprintBacklogService = scrumArtifactsService.AddComponent(
                "Sprint Backlog Service",
                "Lógica de negocio para Sprint Backlog",
                "Spring Service"
            );

            IncrementService = scrumArtifactsService.AddComponent(
                "Increment Service",
                "Lógica de negocio para incrementos",
                "Spring Service"
            );

            DefinitionOfDoneService = scrumArtifactsService.AddComponent(
                "Definition of Done Service",
                "Lógica de negocio para DoD",
                "Spring Service"
            );

            EstimationService = scrumArtifactsService.AddComponent(
               "Estimation Service",
               "Gestión de story points y estimaciones",
               "Spring Service"
           );

            // Services para ceremonias
            SprintPlanningService = scrumArtifactsService.AddComponent(
                "Sprint Planning Service",
                "Facilitación de planning y estimaciones",
                "Spring Service"
            );

            // Repositories especializados
            ProductBacklogRepository = scrumArtifactsService.AddComponent(
                "Product Backlog Repository",
                "Acceso a datos de Product Backlog y DoD",
                "Spring Data JPA"
            );

            SprintBacklogRepository = scrumArtifactsService.AddComponent(
                "Sprint Backlog Repository",
                "Acceso a datos de Sprint Backlog",
                "Spring Data JPA"
            );

            SprintRepository = scrumArtifactsService.AddComponent(
                "Sprint Repository",
                "Acceso a datos de Sprints",
                "Spring Data JPA"
            );

            IncrementRepository = scrumArtifactsService.AddComponent(
                "Increment Repository",
                "Acceso a datos de incrementos de producto",
                "Spring Data JPA"
            );

            BacklogRepository = scrumArtifactsService.AddComponent(
                "Backlog Repository",
                "Acceso a datos de backlog (épicas, US, tareas)",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var aiService = managewise.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = managewise.Containers.First(c => c.Name == "Notification Service");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            // Relaciones con API Gateway
            apiGateway.Uses(ProductBacklogController, "Gestiona Product Backlog", "HTTP/REST");
            apiGateway.Uses(SprintBacklogController, "Gestiona Sprint Backlog", "HTTP/REST");
            apiGateway.Uses(IncrementController, "Gestiona incrementos", "HTTP/REST");
            apiGateway.Uses(DefinitionOfDoneController, "Gestiona DoD", "HTTP/REST");
            apiGateway.Uses(SprintController, "Gestiona Sprints", "HTTP/REST");
            apiGateway.Uses(SprintPlanningController, "Gestiona Sprint Planning", "HTTP/REST");
            apiGateway.Uses(EpicController, "Gestiona Épicas", "HTTP/REST");
            apiGateway.Uses(UserStoryController, "Gestiona User Stories", "HTTP/REST");
            apiGateway.Uses(TaskController, "Gestiona Tareas", "HTTP/REST");

            // Relaciones Controllers -> Services
            ProductBacklogController.Uses(ProductBacklogService, "Ejecuta lógica de negocio");
            SprintBacklogController.Uses(SprintBacklogService, "Ejecuta lógica de negocio");
            IncrementController.Uses(IncrementService, "Ejecuta lógica de negocio");
            DefinitionOfDoneController.Uses(DefinitionOfDoneService, "Ejecuta lógica de negocio");
            SprintController.Uses(SprintBacklogService, "Gestiona ciclo de vida de sprints");
            SprintPlanningController.Uses(SprintPlanningService, "Inicia y gestiona planning");
            EpicController.Uses(ProductBacklogService, "Gestiona épicas");
            UserStoryController.Uses(ProductBacklogService, "Gestiona user stories");
            TaskController.Uses(SprintBacklogService, "Gestiona tareas");

            // Relaciones Services -> Repositories
            ProductBacklogService.Uses(ProductBacklogRepository, "Acceso a datos de Product Backlog");
            ProductBacklogService.Uses(BacklogRepository, "Acceso a datos de Épicas, US y Tareas");
            SprintBacklogService.Uses(SprintBacklogRepository, "Acceso a datos de Sprint Backlog");
            SprintBacklogService.Uses(BacklogRepository, "Acceso a datos de Tareas");
            IncrementService.Uses(IncrementRepository, "Acceso a datos de incrementos");
            DefinitionOfDoneService.Uses(ProductBacklogRepository, "Acceso a datos de DoD");
            SprintPlanningService.Uses(SprintRepository, "Acceso a datos de Sprints");
            SprintPlanningService.Uses(ProductBacklogRepository, "Consulta Product Backlog");
            EstimationService.Uses(BacklogRepository, "Gestiona estimaciones");

            // Relaciones entre Services
            SprintPlanningService.Uses(EstimationService, "Utiliza estimaciones para planning");

            // Relaciones con la Base de Datos
            ProductBacklogRepository.Uses(centralDatabase, "Lee/escribe en Product Backlog", "JDBC");
            SprintBacklogRepository.Uses(centralDatabase, "Lee/escribe en Sprint Backlog", "JDBC");
            SprintRepository.Uses(centralDatabase, "Lee/escribe en Sprints", "JDBC");
            IncrementRepository.Uses(centralDatabase, "Lee/escribe en Incrementos", "JDBC");
            BacklogRepository.Uses(centralDatabase, "Lee/escribe en Backlog", "JDBC");

            // Relaciones con otros contenedores
            ProductBacklogService.Uses(aiService, "Usa IA para priorización y sugerencias", "HTTP/REST");
            SprintPlanningService.Uses(projectService, "Consulta información de proyectos", "HTTP/REST");
            SprintPlanningService.Uses(googleMeet, "Crea reuniones para ceremonias de planning", "Google Meet API");
            SprintPlanningService.Uses(notificationService, "Envía notificaciones de eventos de planning", "JMS");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // REMOVED DUPLICATE STYLES - These are already defined in IAMComponents.cs:
            // - Tags.Component
            // - "Spring Boot Controller" 
            // - "Spring Service"
            // - "Spring Data JPA"

            // Keep only unique styles for Scrum-specific components
            styles.Add(new ElementStyle("Product Backlog") { 
                Background = "#3949ab", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Sprint Backlog") { 
                Background = "#43a047", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Increment") { 
                Background = "#8e24aa", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Ceremonies") { 
                Background = "#e53935", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Metrics") { 
                Background = "#fb8c00", 
                Color = "#000000",
                Shape = Shape.Component 
            });

            // Estilos para Repositories
            styles.Add(new ElementStyle("Scrum Repository") { Background = "#b71c1c", Color = "#ffffff", Shape = Shape.Component });
            styles.Add(new ElementStyle("Estimation") { Background = "#8e24aa", Color = "#ffffff", Shape = Shape.Component });
        }

        private void CreateView()
        {
            // FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var scrumArtifactsService = managewise.Containers.First(c => c.Name == "Scrum Artifacts Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                scrumArtifactsService,
                "ScrumArtifactsComponents",
                "Componentes del servicio de Scrum Artifacts"
            );

            // Obtener contenedores y sistemas externos para la vista
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var aiService = managewise.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = managewise.Containers.First(c => c.Name == "Notification Service");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            componentView.AddAllComponents();
            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(aiService);
            componentView.Add(notificationService);
            componentView.Add(projectService);
            componentView.Add(googleMeet);

            // Aplicar tags para estilos
            var components = scrumArtifactsService.Components;
            foreach (var component in components)
            {
                if (component.Technology == "Spring Boot Controller")
                    component.AddTags("Spring Boot Controller");
                if (component.Technology == "Spring Service")
                    component.AddTags("Spring Service");
                if (component.Technology == "Spring Data JPA")
                    component.AddTags("Scrum Repository");
            }

            EstimationService.AddTags("Estimation");
        }
    }
}