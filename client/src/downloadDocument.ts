import toast from 'react-hot-toast';
import { api, type DocumentItem } from './api';

export async function downloadDocument(doc: DocumentItem) {
  try {
    const { data } = await api.get<Blob>(`/documents/${doc.id}/download`, { responseType: 'blob' });
    const url = URL.createObjectURL(data);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = `${doc.displayName}.${doc.fileExtension}`;
    document.body.append(anchor);
    try {
      anchor.click();
    } finally {
      anchor.remove();
      // Give mobile browsers time to start reading the blob.
      window.setTimeout(() => URL.revokeObjectURL(url), 60_000);
    }
  } catch {
    toast.error('Download failed. Please try again.');
  }
}
