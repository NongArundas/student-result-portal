import { createReadStream, promises as fs } from 'node:fs';
import { createServer } from 'node:http';
import { extname, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';

const projectRoot = resolve(fileURLToPath(new URL('..', import.meta.url)));
const buildRoot = resolve(projectRoot, 'dist', 'frontend', 'browser');
const contentTypes = new Map([
  ['.css', 'text/css; charset=utf-8'],
  ['.html', 'text/html; charset=utf-8'],
  ['.ico', 'image/x-icon'],
  ['.js', 'text/javascript; charset=utf-8'],
  ['.json', 'application/json; charset=utf-8'],
  ['.svg', 'image/svg+xml'],
]);

const server = createServer(async (request, response) => {
  if (request.method !== 'GET' && request.method !== 'HEAD') {
    response.writeHead(405, { Allow: 'GET, HEAD' }).end();
    return;
  }

  let pathname;
  try {
    pathname = decodeURIComponent(new URL(request.url ?? '/', 'http://localhost').pathname);
  } catch {
    response.writeHead(400).end('Invalid URL');
    return;
  }

  let filePath = resolve(buildRoot, `.${pathname}`);
  if (filePath !== buildRoot && !filePath.startsWith(`${buildRoot}${sep}`)) {
    response.writeHead(403).end('Forbidden');
    return;
  }

  try {
    if ((await fs.stat(filePath)).isDirectory()) {
      filePath = resolve(filePath, 'index.html');
    }
    await fs.access(filePath);
  } catch (error) {
    if (error.code !== 'ENOENT') {
      console.error('Unable to access dashboard asset:', error);
      response.writeHead(500).end('Unable to load dashboard asset');
      return;
    }

    if (!extname(pathname)) {
      filePath = resolve(buildRoot, 'index.html');
    } else {
      response.writeHead(404).end('Not found');
      return;
    }
  }

  response.setHeader('X-Content-Type-Options', 'nosniff');
  response.setHeader('Content-Type', contentTypes.get(extname(filePath)) ?? 'application/octet-stream');
  if (request.method === 'HEAD') {
    response.writeHead(200).end();
    return;
  }

  response.writeHead(200);
  createReadStream(filePath).pipe(response);
});

const port = Number(process.env.PORT ?? 4200);
server.listen(port, '127.0.0.1', () => {
  console.log(`Student Portal UI: http://127.0.0.1:${port}`);
});

process.on('SIGINT', () => server.close(() => process.exit(0)));
