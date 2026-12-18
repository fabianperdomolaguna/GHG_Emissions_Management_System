# CEM Web App - Frontend

Angular app for the CEM API.

## Run

```shell
cd src/frontend/cem_web_app
pnpm install
pnpm start      # dev server
pnpm build      # production build in dist/
```

The API URL is `http://localhost:5101`. Change it in `src/app/core/config/api.config.ts`.

## Folders

| Folder | Holds |
|---|---|
| `src/app/` | Root shell and routes |
| `src/app/core/` | Shared services, API config and error handling |
| `src/app/layout/` | Sidebar and topbar |
| `src/app/shared/components/` | Toast and confirm dialog |
| `src/app/features/companies/` | Companies page and API client |
| `src/styles/` | Theme variables and base styles |

Each component has its own `.html`, `.css` and `.ts` files.

## Routes

| Path | Page |
|---|---|
| `/companies` | Companies page |
| `''`, `**` | Redirect to `/companies` |

## Main parts

- `layout/sidebar`: navigation. Collapses on desktop and opens on small screens.
- `layout/topbar`: title, count, search and main action.
- `core/services/workspace-shell.service.ts`: shared state for the sidebar, search text and topbar.
- `features/companies`: company table and create/edit form.
- `features/companies/services/companies.api.ts`: calls the companies endpoints.
- `core/http/api-error.ts`: turns API errors into a message and field errors.
- `shared/components/toast`: short messages. Errors stay until closed.
- `shared/components/confirm-dialog`: asks before delete.
