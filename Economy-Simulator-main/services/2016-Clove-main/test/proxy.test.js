import { expect } from "chai";
jest.mock('next/config', () => () => ({
  publicRuntimeConfig: {
    backend: {
      baseUrl: 'https://www.Clove.com',
    }
  }
}));

import { UrlUtilities } from "../pages/api/proxy";

describe('UrlUtilities.IsSafe()', () => {
  it('must return that a valid URL is safe', () => {
    const result = UrlUtilities.isSafe('https://www.Clove.com/test/goodUrl');
    expect(result).eq(true);
  });
  it('must return that a valid uppercase URL is safe', () => {
    const result = UrlUtilities.isSafe(('https://www.Clove.com/test/goodUrl').toUpperCase());
    expect(result).eq(true);
  });
  it('must return that a valid URL on different subdomain is safe', () => {
    const result = UrlUtilities.isSafe('https://api.Clove.com/test/goodUrl');
    expect(result).eq(true);
  });
  it('must return that a similar but invalid url is NOT safe', () => {
    for (const item of ['https://www.Clovelabs.com/test/badUrl', 'https://www.Clove.co/test/badUrl', 'https://www.Clove-com.com/test/badUrl']) {
      const result = UrlUtilities.isSafe(item);
      expect(result).eq(false);
    }
  });
});